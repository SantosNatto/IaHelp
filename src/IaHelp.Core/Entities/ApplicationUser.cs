using Microsoft.AspNetCore.Identity;

namespace IaHelp.Core.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; }
        public byte[] CpfEncrypted { get; set; }
        public string Department { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
