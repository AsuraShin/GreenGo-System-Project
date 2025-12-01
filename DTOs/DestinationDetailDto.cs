using System.Collections.Generic;

namespace GreenGoBackend.DTOs
{
   
    public class DestinationDetailDto : DestinationSummaryDto
    {
        public List<ActivityDto> Activities { get; set; } = new List<ActivityDto>();
        public List<AvailabilityDto> Availabilities { get; set; } = new List<AvailabilityDto>();

        public string? GalleryImages { get; set; }

    }


} 