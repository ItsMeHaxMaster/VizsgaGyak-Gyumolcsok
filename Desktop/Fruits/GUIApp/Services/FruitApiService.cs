using DataAccess;
using System.Net.Http.Json;

namespace GUIApp.Services
{
    public class FruitApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public FruitApiService(string baseUrl = "http://localhost:3000")
        {
            _httpClient = new HttpClient();
            _baseUrl = baseUrl;
        }

        public async Task<List<Gyumolcs>> GetAllFruitsAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<Gyumolcs>>($"{_baseUrl}/fruits");
                return response ?? new List<Gyumolcs>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading data: {ex.Message}");
                return new List<Gyumolcs>();
            }
        }

        public async Task<Gyumolcs?> GetFruitByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Gyumolcs>($"{_baseUrl}/fruits/{id}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading data: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Erkezes>> GetArrivalsAsync(int gyumolcsId)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<Erkezes>>($"{_baseUrl}/erkezes/{gyumolcsId}");
                return response ?? new List<Erkezes>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error downloading arrivals: {ex.Message}");
                return new List<Erkezes>();
            }
        }

        public async Task<bool> AddFruitAsync(Gyumolcs fruit)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/fruits", new
                {
                    nev = fruit.Nev,
                    megjegyzes = fruit.Megjegyzes,
                    nev_eng = fruit.NevEng,
                    alt_szoveg = fruit.AltSzoveg,
                    src = fruit.Src
                });
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding fruit: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateFruitAsync(int id, Gyumolcs fruit)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/fruits/{id}", new
                {
                    nev = fruit.Nev,
                    megjegyzes = fruit.Megjegyzes,
                    nev_eng = fruit.NevEng,
                    alt_szoveg = fruit.AltSzoveg,
                    src = fruit.Src
                });
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing fruit: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteFruitAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/fruits/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting fruit: {ex.Message}");
                return false;
            }
        }
    }
}
