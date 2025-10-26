using System;

namespace CountryApi.Models
{
    public class Language
    {
        public int LanguageId { get; set; }
        public string? Iso639_1 { get; set; }
        public string? Iso639_2 { get; set; }
        public string LanguageName { get; set; }
        public string NativeName { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }
    }
}
