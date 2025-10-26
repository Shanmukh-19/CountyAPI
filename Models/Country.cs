using System;
using System.Collections.Generic;

namespace CountryApi.Models{
    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public long CountryPopulation { get; set; }
        public string NativeName { get; set; }
        public string Region { get; set; }
        public string SubRegion { get; set; }
        public string Capital { get; set; }
        public string? Flag { get; set; }

        public List<Currency> Currencies { get; set; }
        public List<Language> Languages { get; set; }
        public List<TopLevelDomain> TopLevelDomains { get; set; }
    }
}

