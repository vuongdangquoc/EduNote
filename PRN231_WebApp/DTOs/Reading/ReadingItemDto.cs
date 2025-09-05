namespace PRN231_WebApp.DTOs.Reading
{
    public class ReadingItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsPremium { get; set; }
    }
}
