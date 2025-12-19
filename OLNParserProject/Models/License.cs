using Newtonsoft.Json;

namespace OLNParserTestProject
{
public class License()
    {        
        [JsonProperty("First name")]
        public string FirstName { get; set; } = ""; 

        [JsonProperty("Last name")]
        public string LastName { get; set; } = "";

        [JsonProperty("Middle name")]
        public string MiddleName { get; set; } = "";

        [JsonProperty("Race")]
        public string Race { get; set; } = "";

        [JsonProperty("Sex")]
        public string Sex { get; set; } = "";

        [JsonProperty("Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [JsonProperty("Height")]
        public string Height { get; set; } = "";

        [JsonProperty("Weight")]
        public string Weight { get; set; } = "";

        [JsonProperty("Hair color")]
        public string HairColor { get; set; } = "";

        [JsonProperty("Eye color")]
        public string EyeColor { get; set; } = "";

        [JsonProperty("Operator License Number / OLN")]
        public string OLN { get; set; } = "";     

        [JsonProperty("Class")]
        public string LicenseClass { get; set; } = "";
        
        [JsonProperty("Expiration Date")]
        public DateTime? ExpirationDate { get; set; }

        [JsonProperty("Social Security Number")]
        public string SSN { get; set; } = "";          
          
        [JsonProperty("Physical Street Address")]
        public string Address { get; set; } = "";
        
        public string City { get; set; } = "";
        
        public string State { get; set; } = "";
        [JsonProperty("Zip Code")]
        public string ZipCode { get; set; } = "";
        
        public string County { get; set; } = "";        
    }
}
