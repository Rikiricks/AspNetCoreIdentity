namespace AspDotNetCoreIdentity.ApiService.Model
{
    public class JwtOptions
    {
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string SecretKey { get; set; }
        public int ExpirationInMinutes { get; set; } = 60;
    }
}
