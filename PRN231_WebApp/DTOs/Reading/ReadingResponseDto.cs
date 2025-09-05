using System.Text.Json.Serialization;

namespace PRN231_WebApp.DTOs.Reading
{
    public class ReadingResponseDto
    {
        [JsonPropertyName("tongSo")]
        public int TongSo { get; set; }

        [JsonPropertyName("duLieu")]
        public List<ReadingItemDto> DuLieu { get; set; }
    }
}
