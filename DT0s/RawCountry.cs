using System;

namespace CountryApi.DTOs
{
    public class RawCountry
    {
        public string Name { get; set; }
        public long Population { get; set; }
        public string NativeName { get; set; }
        public string Region { get; set; }
        public string Subregion { get; set; }
        public string Capital { get; set; }
        public RawFlags? Flags { get; set; }

        public List<string> TopLevelDomain { get; set; }
        public List<RawCurrency> Currencies { get; set; }
        public List<RawLanguage> Languages { get; set; }
    }
}

