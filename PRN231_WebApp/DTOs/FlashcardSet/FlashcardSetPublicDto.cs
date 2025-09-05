namespace PRN231_WebApp.DTOs.FlashcardSet
{
    public class FlashcardSetPublicDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
