namespace GreenGoBackend.DTOs
{
    public class DestinationSummaryDto
    {
        public int DestinationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CityName { get; set; }      // Changed from City to match Location.CityName
        public string CategoryName { get; set; }  // Changed to match Category.CategoryName
        public bool RequiresPayment { get; set; }
        public string Photos { get; set; }        // Changed from ImageUrl to match Destination.Photos
        // Add other properties if needed by the frontend, e.g., AverageRating
        public decimal AverageRating { get; set; }
        public string? PriceLabel { get; set; }
        public string? HoursDaily { get; set; }
        public string? HoursNotice { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public string? GoogleMapsEmbedUrl { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public decimal? EntranceFee { get; set; } // Maps to 'Price' in frontend
        public string? Highlights { get; set; }
        public string? GalleryImages { get; set; }
        public string? IncludedServices { get; set; }
    }

    // --- DTO for Handling Form Data with Files ---
    public class DestinationInputDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }

        // New Fields
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public string? GoogleMapsEmbedUrl { get; set; }
        public string? HoursDaily { get; set; }
        public string? Highlights { get; set; }

        public decimal EntranceFee { get; set; }
        public decimal SustainabilityRating { get; set; }

        // File Uploads
        public IFormFile? MainImage { get; set; }
        public List<IFormFile>? GalleryImages { get; set; }

        // JSON String for Activities
        public string? ActivitiesJson { get; set; }
    }
}
