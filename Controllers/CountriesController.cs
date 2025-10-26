using Microsoft.AspNetCore.Mvc;
using CountryApi.Data;

namespace CountryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CountriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllCountries()
        {
            var countries = _context.Countries
                .Select(c => new
                {
                    c.CountryName,
                    c.CountryPopulation,
                    c.Region,
                    c.Capital,
                    c.Flag
                })
                .ToList();

            return Ok(countries);
        }

        [HttpGet("region/{region}")]
        public IActionResult GetByRegion(string region)
        {
            var countries = _context.Countries
                .Where(c => c.Region.ToLower().Contains(region.ToLower()))
                .Select(c => new
                {
                    c.CountryName,
                    c.CountryPopulation,
                    c.Region,
                    c.Capital,
                    c.Flag
                })
                .ToList();

            return Ok(countries);
        }
        [HttpGet("country/{country}")]
        public IActionResult GetByCountry(string country)
        {
            var countries = _context.Countries
                .Where(c => c.CountryName.ToLower().Contains(country.ToLower()))
                .Select(c => new
                {
                    c.CountryName,
                    c.CountryPopulation,
                    c.Region,
                    c.Capital,
                    c.Flag
                })
                .ToList();
            return Ok(countries);
        }
        [HttpGet("preview/{country}")]
        public IActionResult GetCountryPreview(string country)
        {
            var countries = _context.Countries
                .Where(c => c.CountryName.ToLower() == country.ToLower())
                .Select(c => new
                {
                    c.CountryName,
                    c.NativeName,
                    c.CountryPopulation,
                    c.Flag,
                    c.Region,
                    c.SubRegion,
                    c.Capital,
                    TopLevelDomains = c.TopLevelDomains.Select(t => t.Domain).ToList(),
                    Currencies = c.Currencies.Select(cur => cur.CurrencyName).ToList(),
                    Languages = c.Languages.Select(lang => lang.LanguageName).ToList()
                })
                .ToList();
            return Ok(countries);
        }
    }
}