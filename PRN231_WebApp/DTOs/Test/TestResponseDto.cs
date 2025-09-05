using PRN231_WebApp.DTOs.Reading;
using System.Text.Json.Serialization;

namespace PRN231_WebApp.DTOs.Test
{
    public class TestResponseDto
    {
        [JsonPropertyName("tongSo")]
        public int TongSo { get; set; }

        [JsonPropertyName("duLieu")]
        public List<TestItemDto> DuLieu { get; set; }
    }
}
