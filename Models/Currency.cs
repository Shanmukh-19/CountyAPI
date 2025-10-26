using System;

namespace CountryApi.Models
{
    public class Currency
    {
        public int CurrencyId { get; set; }
        public string Code { get; set; }
        public string CurrencyName { get; set; }
        public string Symbol { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }
    }
}

