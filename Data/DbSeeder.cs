using GreenGoBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.RegularExpressions; // Required for time parsing

namespace GreenGoBackend.Data
{
    public class DbSeeder
    {

        private static string FixImagePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";

            // 1. Find the old base path
            string oldBasePath = "/Content/images/";

            // 2. Find the filename (everything after the last /)
            string filename = path.Substring(path.LastIndexOf('/') + 1);

            // 3. Rebuild the new, correct path: /Images/filename.jpg
            return "/Images/" + filename;
        }

        public static void SeedData(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // --- Seed Categories (Your code is fine) ---
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { CategoryName = "Parks & Nature Reserve", Description = "Green spaces and natural parks" },
                    new Category { CategoryName = "Museums & Learning Centers", Description = "Educational and cultural venues" }
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            // --- Seed Locations (Your code is fine) ---
            if (!context.Locations.Any())
            {
                var locations = new List<Location>
                {
                    new Location { CityName = "Quezon City", Region = "NCR" },
                    new Location { CityName = "Manila", Region = "NCR" },
                    new Location { CityName = "Makati", Region = "NCR" },
                    new Location { CityName = "Pasig", Region = "NCR" },
                    new Location { CityName = "Taguig", Region = "NCR" },
                    new Location { CityName = "Pasay", Region = "NCR" },
                    new Location { CityName = "Parañaque", Region = "NCR" },
                    new Location { CityName = "Las Piñas", Region = "NCR" },
                    new Location { CityName = "Muntinlupa", Region = "NCR" },
                    new Location { CityName = "Mandaluyong", Region = "NCR" },
                    new Location { CityName = "Marikina", Region = "NCR" },
                    new Location { CityName = "San Juan", Region = "NCR" },
                    new Location { CityName = "Caloocan", Region = "NCR" },
                    new Location { CityName = "Malabon", Region = "NCR" },
                    new Location { CityName = "Navotas", Region = "NCR" },
                    new Location { CityName = "Valenzuela", Region = "NCR" }
                };
                context.Locations.AddRange(locations);
                context.SaveChanges();
            }

            // --- Seed Payment Methods (Your code is fine) ---
            if (!context.PaymentMethods.Any())
            {
                var paymentMethods = new List<PaymentMethod>
                {
                    new PaymentMethod { MethodName = "GCash", IsActive = true, Description = "Mobile wallet payment", ProcessingFee = 0 },
                    new PaymentMethod { MethodName = "PayPal", IsActive = true, Description = "Online payment platform", ProcessingFee = 2.50m },
                    new PaymentMethod { MethodName = "Credit Card", IsActive = true, Description = "Visa, Mastercard, etc.", ProcessingFee = 3.00m },
                    new PaymentMethod { MethodName = "Debit Card", IsActive = true, Description = "Bank debit cards", ProcessingFee = 1.50m },
                    new PaymentMethod { MethodName = "Cash", IsActive = true, Description = "Pay on location", ProcessingFee = 0 }
                };
                context.PaymentMethods.AddRange(paymentMethods);
                context.SaveChanges();
            }

            // --- Step 1: Seed Destinations (Corrected) ---
            if (!context.Destinations.Any())
            {
                var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "placesData.json");
                if (File.Exists(jsonPath))
                {
                    Console.WriteLine("📁 Loading destinations...");
                    var json = File.ReadAllText(jsonPath);
                    using var jsonDoc = JsonDocument.Parse(json);
                    var root = jsonDoc.RootElement;
                    var placesArray = root.ValueKind == JsonValueKind.Array ? root : root.GetProperty("Places");

                    var destinations = new List<Destination>();
                    var categories = context.Categories.ToList();
                    var locations = context.Locations.ToList();

                    foreach (var place in placesArray.EnumerateArray())
                    {
                        var cityName = place.GetProperty("City").GetString() ?? "";
                        var categoryName = place.TryGetProperty("Type", out var typeProp) ? typeProp.GetString() : "";
                        var location = locations.FirstOrDefault(l => l.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase));
                        var category = categories.FirstOrDefault(c => c.CategoryName.Contains(categoryName ?? "", StringComparison.OrdinalIgnoreCase));
                        var price = ParsePrice(place, "PriceAdult");

                        destinations.Add(new Destination
                        {
                            Name = place.GetProperty("Name").GetString() ?? "",
                            City = cityName,
                            Description = place.TryGetProperty("Description", out var desc) ? desc.GetString() : "",

                            // === FIX: Use the new FixImagePath helper ===
                            Photos = FixImagePath(place.TryGetProperty("ImageUrl", out var img) ? img.GetString() : ""),
                            GalleryImages = ParseStringArray(place, "GalleryImages", FixImagePath), // Pass helper

                            Address = place.TryGetProperty("LocationText", out var loc) ? loc.GetString() : "",
                            Latitude = ParseDecimal(place, "Latitude"),
                            Longitude = ParseDecimal(place, "Longitude"),
                            EntranceFee = price,
                            RequiresPayment = (price > 0),
                            GoogleMapsEmbedUrl = place.TryGetProperty("GoogleMapsEmbedUrl", out var map) ? map.GetString() : "",
                            PriceLabel = place.TryGetProperty("PriceLabel", out var pl) ? pl.GetString() : "",
                            HoursDaily = place.TryGetProperty("HoursDaily", out var hd) ? hd.GetString() : "",
                            HoursNotice = place.TryGetProperty("HoursNotice", out var hn) ? hn.GetString() : "",
                            ContactPhone = place.TryGetProperty("ContactPhone", out var cp) ? cp.GetString() : "",
                            ContactEmail = place.TryGetProperty("ContactEmail", out var ce) ? ce.GetString() : "",
                            Highlights = ParseStringArray(place, "Highlights"),
                            IncludedServices = ParseStringArray(place, "IncludedServices"),
                            CategoryId = category?.CategoryId ?? categories.First().CategoryId,
                            LocationId = location?.LocationId ?? locations.First().LocationId
                        });
                    }
                    context.Destinations.AddRange(destinations);
                    context.SaveChanges();
                    Console.WriteLine($"✅ Seeded {destinations.Count} destinations.");
                }
            }

            // --- Step 2: Seed Activities (Corrected) ---
            if (!context.Activities.Any() && context.Destinations.Any())
            {
                Console.WriteLine("📁 Loading Activities...");
                var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "placesData.json");
                var json = File.ReadAllText(jsonPath);
                using var jsonDoc = JsonDocument.Parse(json);
                var root = jsonDoc.RootElement;
                var placesArray = root.ValueKind == JsonValueKind.Array ? root : root.GetProperty("Places");

                var allDestinations = context.Destinations.ToList();
                var newActivities = new List<Activity>();

                foreach (var place in placesArray.EnumerateArray())
                {
                    var destName = place.GetProperty("Name").GetString();
                    var destination = allDestinations.FirstOrDefault(d => d.Name == destName);
                    if (destination != null && place.TryGetProperty("Activities", out var activitiesArray) && activitiesArray.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var act in activitiesArray.EnumerateArray())
                        {
                            var fee = ParsePrice(act, "Price");
                            newActivities.Add(new Activity
                            {
                                DestinationId = destination.DestinationId,
                                ActivityName = act.GetProperty("Name").GetString() ?? "",
                                Fee = fee,
                                Description = act.TryGetProperty("Description", out var desc) ? desc.GetString() : "",

                                // === FIX: Use the new FixImagePath helper ===
                                ImageUrl = FixImagePath(act.TryGetProperty("ImageUrl", out var img) ? img.GetString() : ""),

                                IsFree = (fee == 0),
                                IsAvailable = true
                            });
                        }
                    }
                }
                if (newActivities.Any())
                {
                    context.Activities.AddRange(newActivities);
                    context.SaveChanges();
                    Console.WriteLine($"✅ Seeded {newActivities.Count} activities.");
                }
            }

            // --- Step 3: Seed Top Attractions (Corrected) ---
            if (!context.TopAttractions.Any() && context.Destinations.Any())
            {
                Console.WriteLine("Finding destinations to feature as Top Attractions...");
                var topAttractionNames = new List<string> { "La Mesa Ecopark", "Rizal Park (Luneta)", "Quezon Memorial Circle", "National Museum of Fine Arts", "Intramuros", "Manila Cathedral", "Manila Ocean Park", "The Mind Museum", "Yuchengco Museum" };
                var destinationsToFeature = context.Destinations.Where(d => topAttractionNames.Contains(d.Name)).ToList();
                var newTopAttractions = new List<TopAttraction>();
                foreach (var dest in destinationsToFeature)
                {
                    newTopAttractions.Add(new TopAttraction
                    {
                        DestinationId = dest.DestinationId,
                        FeaturedDate = DateTime.Now,
                        ReasonForFeaturing = "Featured on launch"
                    });
                }
                if (newTopAttractions.Any())
                {
                    context.TopAttractions.AddRange(newTopAttractions);
                    context.SaveChanges();
                    Console.WriteLine($"✅ Seeded {newTopAttractions.Count} Top Attractions.");
                }
            }

            // --- Step 4: Seed Availabilities (NEW) ---
            if (!context.Availabilities.Any() && context.Destinations.Any())
            {
                Console.WriteLine("📁 Parsing weekly availability from JSON...");
                var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "placesData.json");
                var json = File.ReadAllText(jsonPath);
                using var jsonDoc = JsonDocument.Parse(json);
                var root = jsonDoc.RootElement;
                var placesArray = root.ValueKind == JsonValueKind.Array ? root : root.GetProperty("Places");

                var allDestinations = context.Destinations.ToList();
                var newAvailabilities = new List<Availability>();

                foreach (var place in placesArray.EnumerateArray())
                {
                    var destName = place.GetProperty("Name").GetString();
                    var destination = allDestinations.FirstOrDefault(d => d.Name == destName);

                    if (destination != null)
                    {
                        var hoursDaily = place.TryGetProperty("HoursDaily", out var hd) ? hd.GetString() ?? "" : "";
                        var hoursNotice = place.TryGetProperty("HoursNotice", out var hn) ? hn.GetString() ?? "" : "";

                        var weeklySchedule = CreateWeeklyAvailability(destination.DestinationId, hoursDaily, hoursNotice);
                        newAvailabilities.AddRange(weeklySchedule);
                    }
                }

                if (newAvailabilities.Any())
                {
                    context.Availabilities.AddRange(newAvailabilities);
                    context.SaveChanges();
                    Console.WriteLine($"✅ Seeded {newAvailabilities.Count} weekly availability records.");
                }
            }

            // --- Seed Sample Tips ---
            if (!context.Tips.Any())
            {
                var tips = new List<Tip>
                {
                    new Tip { Title = "Bring Reusable Water Bottles", Content = "Help reduce plastic waste by bringing your own refillable water bottle.", Category = "Eco-Friendly Practices" },
                    new Tip { Title = "Use Public Transportation", Content = "Take the MRT, LRT, or buses to reduce carbon emissions.", Category = "Transportation" },
                    new Tip { Title = "Respect Wildlife", Content = "Observe animals from a distance and never feed them.", Category = "Nature Conservation" },
                    new Tip { Title = "Pack Out Your Trash", Content = "Always bring your garbage with you and dispose of it properly.", Category = "Waste Management" },
                    new Tip { Title = "Support Local Communities", Content = "Buy from local vendors and artisans to support the local economy.", Category = "Community Support" }
                };
                context.Tips.AddRange(tips);
                context.SaveChanges();
            }
        }

        // --- HELPER METHODS ---

        private static List<Availability> CreateWeeklyAvailability(int destinationId, string hoursDaily, string hoursNotice)
        {
            var schedule = new List<Availability>();
            var daysOfWeek = new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

            var startTime = TimeSpan.Zero;
            var endTime = new TimeSpan(23, 59, 59);
            var openDays = new List<string>();

            // Regex to find times like "8:00 AM - 5:00 PM"
            var timeRegex = new Regex(@"(\d{1,2}:\d{2}\s*[AP]M)\s*-\s*(\d{1,2}:\d{2}\s*[AP]M)", RegexOptions.IgnoreCase);
            var timeMatch = timeRegex.Match(hoursDaily);

            if (timeMatch.Success)
            {
                startTime = ParseTimeSpan(timeMatch.Groups[1].Value);
                endTime = ParseTimeSpan(timeMatch.Groups[2].Value);
            }
            else if (hoursDaily.Contains("24 hours"))
            {
                // StartTime and EndTime are already set for 24 hours
            }

            // Determine open days
            string dayPart = hoursDaily.Split(',')[0].Trim().ToLower();
            if (dayPart.Contains("daily"))
            {
                openDays.AddRange(daysOfWeek);
            }
            else if (dayPart.Contains("monday - friday"))
            {
                openDays.AddRange(new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" });
            }
            else if (dayPart.Contains("tuesday - sunday"))
            {
                openDays.AddRange(new[] { "Sunday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            }
            else
            {
                // Default to all days if parse fails, can be refined
                openDays.AddRange(daysOfWeek);
            }

            // Handle closures from notice
            if (hoursNotice.ToLower().Contains("closed on mondays"))
            {
                openDays.Remove("Monday");
            }

            // Create 7 records
            foreach (var day in daysOfWeek)
            {
                bool isOpen = openDays.Contains(day);
                schedule.Add(new Availability
                {
                    DestinationId = destinationId,
                    DayOfWeek = day,
                    StartTime = isOpen ? startTime : TimeSpan.Zero,
                    EndTime = isOpen ? endTime : TimeSpan.Zero,
                    IsAvailable = isOpen,
                    Notes = hoursNotice,
                    AvailableDate = DateTime.MinValue // Mark as a recurring template, not a specific date
                });
            }
            return schedule;
        }

        private static TimeSpan ParseTimeSpan(string timeStr)
        {
            if (DateTime.TryParse(timeStr, out DateTime dt))
            {
                return dt.TimeOfDay;
            }
            return TimeSpan.Zero;
        }

        private static decimal ParseDecimal(JsonElement element, string propertyName, decimal defaultValue = 0)
        {
            if (element.TryGetProperty(propertyName, out var prop))
            {
                if (prop.ValueKind == JsonValueKind.Number) return prop.GetDecimal();
                if (prop.ValueKind == JsonValueKind.String && decimal.TryParse(prop.GetString(), out var val)) return val;
            }
            return defaultValue;
        }

        private static decimal ParsePrice(JsonElement element, string propertyName, decimal defaultValue = 0)
        {
            if (element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.String)
            {
                string priceString = prop.GetString() ?? "";
                if (priceString.Equals("Free", StringComparison.OrdinalIgnoreCase) ||
                    priceString.Equals("donation suggested", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrEmpty(priceString))
                {
                    return 0;
                }
                priceString = priceString.Replace("₱", "").Replace("+", "").Replace(",", "").Trim();
                if (priceString.Contains('-'))
                {
                    priceString = priceString.Split('-')[0].Trim();
                }
                if (decimal.TryParse(priceString, out var val)) return val;
            }
            else if (element.TryGetProperty(propertyName, out prop) && prop.ValueKind == JsonValueKind.Number)
            {
                return prop.GetDecimal();
            }
            return defaultValue;
        }

        private static string ParseStringArray(JsonElement element, string propertyName, Func<string, string> pathFixer = null)
        {
            if (element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.Array)
            {
                var items = prop.EnumerateArray()
                    .Select(x => x.GetString())
                    .Where(x => !string.IsNullOrEmpty(x));

                // If a path fixer was provided, apply it
                if (pathFixer != null)
                {
                    items = items.Select(pathFixer);
                }

                return string.Join(" | ", items);
            }
            return "";
        }
    }
}