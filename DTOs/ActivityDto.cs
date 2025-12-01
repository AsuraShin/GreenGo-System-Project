namespace GreenGoBackend.DTOs
{
    public class ActivityDto
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public string? Description { get; set; }
        public decimal Fee { get; set; }
        public string? ImageUrl { get; set; }
    }
}