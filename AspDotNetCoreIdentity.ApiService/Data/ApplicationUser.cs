using Microsoft.AspNetCore.Identity;

namespace AspDotNetCoreIdentity.ApiService.Data
{
    public sealed class ApplicationUser : IdentityUser
    {
        public bool EnableNotification { get; set; }
        public string Initials { get; set; } = string.Empty;
    }
}
