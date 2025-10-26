using System;

namespace CountryApi.Models
{
    public class TopLevelDomain
    {
        public int TopLevelDomainId { get; set; }
        public string Domain { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }
    }
}

