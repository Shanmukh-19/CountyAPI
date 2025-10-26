using Newtonsoft.Json;
using CountryApi.Models;
using CountryApi.DTOs;

namespace CountryApi.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Prevent duplicate seeding
            if (context.Countries.Any()) return;

            var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "data.json");
            var json = File.ReadAllText(jsonPath);
            Console.WriteLine("JSON preview:");
            Console.WriteLine(json.Substring(0, Math.Min(json.Length, 500)));
            var rawCountries = JsonConvert.DeserializeObject<List<RawCountry>>(json);

            foreach (var raw in rawCountries)
            {
                var country = new Country
                {
                    CountryName = raw.Name,
                    CountryPopulation = raw.Population,
                    NativeName = raw.NativeName,
                    Region = raw.Region,
                    SubRegion = raw.Subregion,
                    Capital = string.IsNullOrWhiteSpace(raw.Capital) ? "Unknown" : raw.Capital,
                    Flag = raw.Flags?.Svg ?? raw.Flags?.Png,

                    TopLevelDomains = raw.TopLevelDomain?.Select(t => new TopLevelDomain
                    {
                        Domain = t
                    }).ToList(),

                    Currencies = raw.Currencies?.Select(c => new Currency
                    {
                        Code = c.Code,
                        CurrencyName = c.Name,
                        Symbol = c.Symbol
                    }).ToList(),

                    Languages = raw.Languages?.Select(l => new Language
                    {
                        Iso639_1 = string.IsNullOrWhiteSpace(l.Iso639_1) ? "empty" : l.Iso639_1,
                        Iso639_2 = string.IsNullOrWhiteSpace(l.Iso639_2) ? "empty" : l.Iso639_2,
                        LanguageName = l.Name,
                        NativeName = string.IsNullOrWhiteSpace(l.NativeName) ? "No Native Name" : l.NativeName
                    }).ToList()
                };

                context.Countries.Add(country);
            }

            try
            {
                context.SaveChanges();
                Console.WriteLine("Seeding completed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding failed: {ex.Message}");
            }

        }
    }
}
