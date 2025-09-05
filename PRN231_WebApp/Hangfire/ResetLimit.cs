namespace PRN231_WebApp.Hangfire
{
    public class ResetLimit
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ResetLimit(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task ExecuteAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var baseUrl = $"{GetApiBaseUrl()}/api/Limit/admin/reset-limits";

            try
            {
                var response = await client.PostAsync(baseUrl, null); // nếu không cần body

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to reset limits: {response.StatusCode} - {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                // Ghi log hoặc xử lý lỗi tùy ý
                Console.WriteLine($"Error in Hangfire ResetLimit: {ex.Message}");
                throw;
            }
        }

        private string GetApiBaseUrl()
        {
            return _configuration["ApiSettings:BaseUrl"] ?? "";
        }
    }
}
