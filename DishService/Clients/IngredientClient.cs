using System.Net.Http.Json;

namespace DishService.Clients
{
    // перевірка існування ingredientIds у IngredientService
    public class IngredientClient
    {
        private readonly HttpClient _http;
        private readonly ILogger<IngredientClient> _logger;

        public IngredientClient(HttpClient http, ILogger<IngredientClient> logger)
        {
            _http = http;
            _logger = logger;
        }

        // повертає масив відсутніх id (порожній — всі існують)
        public async Task<int[]> GetMissingIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
        {
            if (ids == null || !ids.Any()) return Array.Empty<int>();

            var query = string.Join(',', ids);
            var url = $"/api/ingredients/exists?ids={query}";

            try
            {
                var resp = await _http.GetFromJsonAsync<int[]>(url, ct);
                return resp ?? Array.Empty<int>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling IngredientService at {Url}", url);
                // у разі помилки зовнішнього сервісу — перевірка не пройдена
                return ids.ToArray();
            }
        }
    }
}
