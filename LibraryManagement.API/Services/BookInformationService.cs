namespace LibraryManagement.API.Services
{

    public class BookInformationService
    {
        private readonly HttpClient _httpClient;

        public BookInformationService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://example.com/")
            };
        }

        public string? GetBookInformation(int id)
        {
            var response = _httpClient.GetAsync($"books/{id}").Result;

            response.EnsureSuccessStatusCode();

            return response.Content.ReadAsStringAsync().Result;
        }
    }
}
