using GreenGoBackend.Data;
using GreenGoBackend.DTOs;
using GreenGoBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Collections.Generic;

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DestinationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment; // For saving uploaded images
        private readonly string _imageBaseUrl = "https://localhost:7053";

        
        public DestinationsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // PUBLIC / USER-FACING ENDPOINTS 
       

        // GET: api/Destinations (Your Full Filter Logic)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DestinationSummaryDto>>> GetDestinations(
             [FromQuery] string? search = null,
             [FromQuery] string? categories = null,
             [FromQuery] string? locations = null,
             [FromQuery] decimal? minPrice = null,
             [FromQuery] decimal? maxPrice = null,
             [FromQuery] double? minRating = null,
             [FromQuery] string? sortBy = null)
        {
            var query = _context.Destinations
                .Include(d => d.Category)
                .Include(d => d.Location)
                .AsQueryable();

            // Filtering
            if (!string.IsNullOrEmpty(search))
                query = query.Where(d => d.Name.Contains(search) || d.Description.Contains(search));

            if (!string.IsNullOrEmpty(categories))
            {
                var cats = categories.Split(',').Select(c => c.Trim().ToLower()).ToList();
                query = query.Where(d => cats.Any(c => d.Category.CategoryName.ToLower().Contains(c)));
            }

            if (!string.IsNullOrEmpty(locations))
            {
                var locs = locations.Split(',').Select(l => l.Trim().ToLower()).ToList();
                query = query.Where(d => locs.Contains(d.Location.CityName.ToLower()));
            }

            if (minPrice.HasValue) query = query.Where(d => d.EntranceFee >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(d => d.EntranceFee <= maxPrice.Value);
            if (minRating.HasValue) query = query.Where(d => d.AverageRating >= (decimal)minRating.Value);

            // Sorting
            switch (sortBy)
            {
                case "price_asc": query = query.OrderBy(d => d.EntranceFee); break;
                case "price_desc": query = query.OrderByDescending(d => d.EntranceFee); break;
                case "rating": query = query.OrderByDescending(d => d.AverageRating); break;
                case "popularity": query = query.OrderByDescending(d => d.TotalReviews); break;
                default: query = query.OrderByDescending(d => d.DestinationId); break;
            }

            // Fetch Raw
            var rawDestinations = await query.Select(d => new {
                d.DestinationId,
                d.Name,
                d.Description,
                d.RequiresPayment,
                d.Photos,
                d.AverageRating,
                d.Location.CityName,
                d.Category.CategoryName,
                d.PriceLabel,
                d.HoursDaily,
                d.HoursNotice,
                d.ContactPhone,
                d.ContactEmail,
                d.GoogleMapsEmbedUrl,
                d.Latitude,
                d.Longitude,
                d.EntranceFee,
                d.Highlights,
                d.IncludedServices,
                d.GalleryImages
            }).ToListAsync();

            //  Map & Fix Images
            var destinationsDto = rawDestinations.Select(d => new DestinationSummaryDto
            {
                DestinationId = d.DestinationId,
                Name = d.Name,
                Description = d.Description,
                RequiresPayment = d.RequiresPayment,
                Photos = string.IsNullOrEmpty(d.Photos) ? null : _imageBaseUrl + d.Photos,
                AverageRating = d.AverageRating,
                CityName = d.CityName,
                CategoryName = d.CategoryName,
                PriceLabel = d.PriceLabel,
                HoursDaily = d.HoursDaily,
                HoursNotice = d.HoursNotice,
                ContactPhone = d.ContactPhone,
                ContactEmail = d.ContactEmail,
                GoogleMapsEmbedUrl = d.GoogleMapsEmbedUrl,
                Latitude = (double)(d.Latitude ?? 0),
                Longitude = (double)(d.Longitude ?? 0),
                EntranceFee = d.EntranceFee,
                Highlights = d.Highlights,
                IncludedServices = d.IncludedServices,
                GalleryImages = string.IsNullOrEmpty(d.GalleryImages) ? "" : string.Join(" | ", d.GalleryImages.Split('|').Select(s => string.IsNullOrEmpty(s.Trim()) ? null : _imageBaseUrl + s.Trim()))
            }).ToList();

            return Ok(destinationsDto);
        }

        // GET: api/Destinations/5 (Your Full Details Logic)
        [HttpGet("{id}")]
        public async Task<ActionResult<DestinationDetailDto>> GetDestination(int id)
        {
            var destination = await _context.Destinations
                .Include(d => d.Category)
                .Include(d => d.Location)
                .Include(d => d.Activities)
                .Include(d => d.Availabilities)
                .FirstOrDefaultAsync(d => d.DestinationId == id);

            if (destination == null) return NotFound(new { message = "Destination not found" });

            var destinationDto = new DestinationDetailDto
            {
                DestinationId = destination.DestinationId,
                Name = destination.Name,
                Description = destination.Description,
                CategoryName = destination.Category?.CategoryName,
                CityName = destination.Location?.CityName,
                RequiresPayment = destination.RequiresPayment,
                EntranceFee = destination.EntranceFee,
                Photos = string.IsNullOrEmpty(destination.Photos) ? null : _imageBaseUrl + destination.Photos,
                GalleryImages = string.IsNullOrEmpty(destination.GalleryImages) ? "" : string.Join(" | ", destination.GalleryImages.Split('|').Select(s => string.IsNullOrEmpty(s.Trim()) ? null : _imageBaseUrl + s.Trim())),
                AverageRating = destination.AverageRating,
                PriceLabel = destination.PriceLabel,
                HoursDaily = destination.HoursDaily,
                HoursNotice = destination.HoursNotice,
                ContactPhone = destination.ContactPhone,
                ContactEmail = destination.ContactEmail,
                GoogleMapsEmbedUrl = destination.GoogleMapsEmbedUrl,
                Latitude = (double)(destination.Latitude ?? 0),
                Longitude = (double)(destination.Longitude ?? 0),
                Highlights = destination.Highlights,
                IncludedServices = destination.IncludedServices,
                Activities = destination.Activities.Select(act => new ActivityDto
                {
                    ActivityId = act.ActivityId,
                    ActivityName = act.ActivityName,
                    Description = act.Description,
                    Fee = act.Fee,
                    ImageUrl = string.IsNullOrEmpty(act.ImageUrl) ? null : _imageBaseUrl + act.ImageUrl
                }).ToList(),
                Availabilities = destination.Availabilities.Select(av => new AvailabilityDto
                {
                    DayOfWeek = av.DayOfWeek,
                    StartTime = av.StartTime,
                    EndTime = av.EndTime,
                    IsAvailable = av.IsAvailable
                }).ToList()
            };

            return Ok(destinationDto);
        }

        // GET: api/Destinations/Featured
        [HttpGet("featured")]
        public async Task<ActionResult<IEnumerable<DestinationSummaryDto>>> GetFeaturedDestinations()
        {
            var featuredDestinations = await _context.TopAttractions
               .Include(t => t.Destination.Category)
               .Include(t => t.Destination.Location)
               .Select(t => t.Destination)
               .ToListAsync();

            var featuredDto = featuredDestinations.Select(d => new DestinationSummaryDto
            {
                DestinationId = d.DestinationId,
                Name = d.Name,
                Description = d.Description,
                CategoryName = d.Category?.CategoryName,
                CityName = d.Location?.CityName,
                RequiresPayment = d.RequiresPayment,
                Photos = string.IsNullOrEmpty(d.Photos) ? null : _imageBaseUrl + d.Photos,
                AverageRating = d.AverageRating,
                // ... (rest of fields same as above)
                PriceLabel = d.PriceLabel,
                EntranceFee = d.EntranceFee
            }).ToList();

            return Ok(featuredDto);
        }

        // GET: api/Destinations/global-search
        [HttpGet("global-search")]
        public async Task<ActionResult<IEnumerable<object>>> GlobalSearch([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query)) return Ok(new List<object>());
            query = query.ToLower();

            var destinations = await _context.Destinations
                .Where(d => d.Name.Contains(query) || d.City.Contains(query))
                .Select(d => new {
                    Id = d.DestinationId,
                    Name = d.Name,
                    Type = "Destination",
                    Location = d.City,
                    Image = string.IsNullOrEmpty(d.Photos) ? null : _imageBaseUrl + d.Photos,
                    Price = d.EntranceFee
                }).Take(5).ToListAsync();

            var activities = await _context.Activities
                .Include(a => a.Destination)
                .Where(a => a.ActivityName.Contains(query))
                .Select(a => new {
                    Id = a.DestinationId,
                    Name = a.ActivityName,
                    Type = "Activity",
                    Location = a.Destination.City,
                    Image = string.IsNullOrEmpty(a.ImageUrl) ? null : _imageBaseUrl + a.ImageUrl,
                    Price = a.Fee
                }).Take(5).ToListAsync();

            var results = destinations.Cast<object>().Concat(activities).Take(8);
            return Ok(results);
        }

        
        // ADMIN / CRUD ENDPOINTS 
       

        // POST: api/Destinations/upload (NEW: Saves file to wwwroot)
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "destinations");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // Unique name to prevent overwrites
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return the relative path for the DB 
            return Ok(new { dbPath = $"/images/destinations/{uniqueFileName}" });
        }

        // POST: api/Destinations (Create)
        [HttpPost]
        public async Task<ActionResult<Destination>> CreateDestination([FromBody] Destination destination)
        {
            _context.Destinations.Add(destination);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Destination created!", id = destination.DestinationId });
        }

        // PUT: api/Destinations/5 (Update)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDestination(int id, [FromForm] DestinationInputDto input)
        {
            var dest = await _context.Destinations
                .Include(d => d.Activities)
                .FirstOrDefaultAsync(d => d.DestinationId == id);

            if (dest == null) return NotFound();

            // 1. Update Basic Fields
            dest.Name = input.Name;
            dest.Description = input.Description;
            dest.CategoryId = input.CategoryId;

            // 2. Update Location & Contact (NEW FIELDS)
            dest.City = input.City; // Assuming you store City name string
                                    // If you use LocationId, map it: dest.LocationId = input.LocationId;

            dest.Address = input.Address;
            dest.ContactPhone = input.ContactPhone;
            dest.ContactEmail = input.ContactEmail;
            dest.GoogleMapsEmbedUrl = input.GoogleMapsEmbedUrl;

            // 3. Update Details (NEW FIELDS)
            dest.HoursDaily = input.HoursDaily;
            dest.Highlights = input.Highlights;
            dest.SustainabilityRating = input.SustainabilityRating;

            // 4. Update Price
            dest.EntranceFee = input.EntranceFee;
            dest.RequiresPayment = input.EntranceFee > 0;

            // 5. Update Main Image (Only if new file provided)
            if (input.MainImage != null)
            {
                dest.Photos = await SaveFile(input.MainImage);
            }

            // 6. Update Gallery (Append/Replace logic)
            if (input.GalleryImages != null && input.GalleryImages.Count > 0)
            {
                var newPaths = new List<string>();
                foreach (var file in input.GalleryImages)
                {
                    newPaths.Add(await SaveFile(file));
                }
                // Replace gallery with new selection
                dest.GalleryImages = string.Join("|", newPaths);
            }

            // 7. Update Activities (Smart Sync)
            if (!string.IsNullOrEmpty(input.ActivitiesJson))
            {
                var newActivities = JsonConvert.DeserializeObject<List<Activity>>(input.ActivitiesJson);

                // A. Remove deleted activities
                if (newActivities != null)
                {
                    var incomingIds = newActivities.Select(a => a.ActivityId).ToList();
                    var toDelete = dest.Activities.Where(a => !incomingIds.Contains(a.ActivityId)).ToList();
                    _context.Activities.RemoveRange(toDelete);

                    // B. Add/Update existing
                    foreach (var act in newActivities)
                    {
                        if (act.ActivityId == 0)
                        {
                            // New Activity
                            act.DestinationId = id; // Link it
                            _context.Activities.Add(act);
                        }
                        else
                        {
                            // Update Existing
                            var existingAct = dest.Activities.FirstOrDefault(a => a.ActivityId == act.ActivityId);
                            if (existingAct != null)
                            {
                                existingAct.ActivityName = act.ActivityName;
                                existingAct.Fee = act.Fee;
                                existingAct.ImageUrl = act.ImageUrl;
                                // Note: If ImageUrl is empty, you might want to keep the old one
                            }
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Updated successfully" });
        }

        // DELETE: api/Destinations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDestination(int id)
        {
            var dest = await _context.Destinations.FindAsync(id);
            if (dest == null) return NotFound(new { message = "Destination not found" });

            _context.Destinations.Remove(dest);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Deleted successfully" });
        }

        private bool DestinationExists(int id)
        {
            return _context.Destinations.Any(e => e.DestinationId == id);
        }

        // --- HELPER: Save Uploaded File ---
        private async Task<string> SaveFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            // Define folder: wwwroot/images/destinations
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "destinations");

            // Create folder if it doesn't exist
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Unique filename to prevent overwrites
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save stream
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return relative path for database
            return $"/images/destinations/{uniqueFileName}";
        }


    }
}
