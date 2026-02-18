using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using RestCountriesApi.Models;
using System.Text.Json;

namespace RestCountriesApi.Service
{
    public class RestService
    {
        private readonly HttpClient httpClient;

        public RestService(HttpClient httpclient)
        {
            httpClient = httpclient;
        }

        //get countries by name
        public async Task<List<Rest>> GetCountriesByName(string name)
        {
            string url = $"https://restcountries.com/v3.1/name/{name}?fields=name,capital,region,subregion,population,flags";

            var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new List<Rest>();
            }

            var json = await response.Content.ReadAsStringAsync();

            var countries = JsonSerializer.Deserialize<List<Rest>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return countries ?? new List<Rest>();
        }

        //get countries by capital
        public async Task<List<Rest>> GetCountriesByCapital(string capital)
        {
            string url = $"https://restcountries.com/v3.1/capital/{capital}?fields=name,capital,region,subregion,population,flags";
            var res = await httpClient.GetAsync(url);
            if (!res.IsSuccessStatusCode)
            {
                return new List<Rest>();
            }
            var json = await res.Content.ReadAsStringAsync();
            var countries = JsonSerializer.Deserialize<List<Rest>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return countries ?? new List<Rest>();
        }

        //get countries by region
        public async Task<List<Rest>> GetCountriesByRegion(string region)
        {
            string url = $"https://restcountries.com/v3.1/region/{region}?fields=name,capital,region,subregion,population,flags";

            var res = await httpClient.GetAsync(url);

            if (!res.IsSuccessStatusCode)
            {
                return new List<Rest>();
            }

            var json = await res.Content.ReadAsStringAsync();

            var countries = JsonSerializer.Deserialize<List<Rest>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return countries ?? new List<Rest>();

        }

        //get countries by subregion
        public async Task<List<Rest>> GetCountriesBySubregion(string subregion)
        {
            string url = $"https://restcountries.com/v3.1/subregion/{subregion}?fields=name,capital,region,subregion,population,flags";
            var res = await httpClient.GetAsync(url);
            if (!res.IsSuccessStatusCode)
            {
                return new List<Rest>();
            }
            var json = await res.Content.ReadAsStringAsync();
            var countries = JsonSerializer.Deserialize<List<Rest>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return countries ?? new List<Rest>();
        }

    }
}
