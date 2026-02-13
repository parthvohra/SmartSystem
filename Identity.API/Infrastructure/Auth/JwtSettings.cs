namespace Identity.API.Infrastructure.Auth
{
    public class JwtSettings
    {
        public string SecretKey { get; set; }
        public int HoursToExpire { get; set; }
        public string Issuer { get; set; }
    }
}
