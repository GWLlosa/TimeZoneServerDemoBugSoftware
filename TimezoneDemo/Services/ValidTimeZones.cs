namespace TimezoneDemo.Services
{
    /// <summary>
    /// Contains valid timezone abbreviations based on Wikipedia's list of time zone abbreviations
    /// https://en.wikipedia.org/wiki/List_of_time_zone_abbreviations
    /// </summary>
    public static class ValidTimeZones
    {
        public static readonly HashSet<string> Abbreviations = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // UTC and variants
            "UTC", "GMT", "Z",
            
            // North America
            "AST", "EST", "EDT", "CST", "CDT", "MST", "MDT", "PST", "PDT",
            "AKST", "AKDT", "HST", "HDT",
            
            // Atlantic
            "AT", "ADT", "NST", "NDT",
            
            // Europe
            "WET", "WEST", "CET", "CEST", "EET", "EEST",
            "BST", "IST", "WEST",
            
            // Asia
            "MSK", "MSD", "GST", "IST", "PKT", "BST", "ICT", "WIB", "WITA", "WIT",
            "CST", "JST", "KST", "ACST", "AEST", "AEDT",
            
            // Australia
            "AWST", "ACWST", "ACST", "ACDT", "AEST", "AEDT",
            
            // Pacific
            "NZST", "NZDT", "FJT", "CHAST", "CHADT",
            
            // South America
            "ART", "BRT", "BRST", "CLT", "CLST", "PET", "VET",
            
            // Africa
            "CAT", "EAT", "SAST", "WAT",
            
            // Middle East
            "AST", "GST", "IRST",
            
            // Military time zones
            "A", "B", "C", "D", "E", "F", "G", "H", "I", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y",
            
            // Additional common abbreviations
            "ACT", "ACWST", "AFT", "AKST", "AKDT", "AMST", "AMT", "ANAT",
            "AQTT", "ART", "AST", "AWST", "AZOST", "AZOT", "AZT", "BDT",
            "BIOT", "BIT", "BOT", "BRST", "BRT", "BST", "BTT", "CAT",
            "CCT", "CDT", "CEST", "CET", "CHADT", "CHAST", "CHOT", "CHOST",
            "CHST", "CHUT", "CIST", "CIT", "CKT", "CLST", "CLT", "COST",
            "COT", "CST", "CT", "CVT", "CWST", "CXT", "DAVT", "DDUT",
            "DFT", "EASST", "EAST", "EAT", "ECT", "EDT", "EEST", "EET",
            "EGST", "EGT", "EIT", "EST", "FET", "FJT", "FKST", "FKT",
            "FNT", "GALT", "GAMT", "GET", "GFT", "GILT", "GIT", "GMT",
            "GST", "GYT", "HDT", "HAEC", "HST", "HKT", "HMT", "HOVST",
            "HOVT", "ICT", "IDLW", "IDT", "IOT", "IRDT", "IRKT", "IRST",
            "IST", "JST", "KALT", "KGT", "KOST", "KRAT", "KST", "LHST",
            "LHDT", "LINT", "MAGT", "MART", "MAWT", "MDT", "MET", "MEST",
            "MHT", "MIST", "MIT", "MMT", "MSK", "MST", "MUT", "MVT",
            "MYT", "NCT", "NDT", "NFT", "NPT", "NST", "NT", "NUT",
            "NZDT", "NZST", "OMST", "ORAT", "PDT", "PET", "PETT", "PGT",
            "PHOT", "PHT", "PKT", "PMDT", "PMST", "PONT", "PST", "PYST",
            "PYT", "RET", "ROTT", "SAKT", "SAMT", "SAST", "SBT", "SCT",
            "SDT", "SGT", "SLST", "SRET", "SRT", "SST", "SYOT", "TAHT",
            "THA", "TFT", "TJT", "TKT", "TLT", "TMT", "TRT", "TOT",
            "TVT", "ULAST", "ULAT", "USZ1", "UTC", "UYST", "UYT", "UZT",
            "VET", "VLAT", "VOLT", "VOST", "VUT", "WAKT", "WAST", "WAT",
            "WEST", "WET", "WIT", "WST", "YAKT", "YEKT"
        };

        public static bool IsValid(string abbreviation)
        {
            return !string.IsNullOrWhiteSpace(abbreviation) && 
                   Abbreviations.Contains(abbreviation);
        }
    }
}
