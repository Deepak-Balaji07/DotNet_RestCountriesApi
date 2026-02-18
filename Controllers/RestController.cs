using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestCountriesApi.Service;

namespace RestCountriesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestController : ControllerBase
    {
        private readonly RestService _restService;
        public RestController(RestService restService)
        {
            _restService = restService;
        }
        [HttpGet("name/{name}")]
        public async Task<IActionResult> Get(string name)
        {
            var countries = await _restService.GetCountriesByName(name);
            if (countries == null || countries.Count == 0)
                return NotFound("No countries found");
            return Ok(countries);
        }

        [HttpGet("region/{region}")]
        public async Task<IActionResult> GetByRegion(string region)
        {
            var countries = await _restService.GetCountriesByRegion(region);
            if (countries == null || countries.Count == 0)
                return NotFound("No countries found for the specified region");
            return Ok(countries);
        }

        [HttpGet("subregion/{subRegion}")]
        public async Task<IActionResult> GetBySubRegion(string subRegion)
        {
            var countries = await _restService.GetCountriesBySubregion(subRegion);
            if (countries == null || countries.Count == 0)
                return NotFound("No countries found for the specified subregion");
            return Ok(countries);
        }

        [HttpGet("capital/{capital}")]
        public async Task<IActionResult> GetByCapital(string capital)
        {
            var countries = await _restService.GetCountriesByCapital(capital);
            if (countries == null || countries.Count == 0)
                return NotFound("No countries found for the specified capital");
            return Ok(countries);
        }
    }
}
