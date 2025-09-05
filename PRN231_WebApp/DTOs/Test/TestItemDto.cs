namespace PRN231_WebApp.DTOs.Test
{
    public class TestItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsPremium { get; set; }
        public int DurationInSeconds { get; set; }
    }
}
