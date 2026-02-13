using System.Text.Json.Serialization;

namespace Identity.API.Common
{
    public class Data
    {
        public string? Token { get; set; }
        [JsonIgnore]
        public string? RefreshToken { get; set; }
        public int? ExpiresIn { get; set; }
    }
}
