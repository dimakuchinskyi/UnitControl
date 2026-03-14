using Microsoft.AspNetCore.Identity;

namespace UnitControl.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Додаткові поля, які використовуються в міграціях
        public string? FullName { get; set; }

        public Guid? PreferredLocationId { get; set; }
        public Location? PreferredLocation { get; set; }

        public override string ToString()
        {
            return string.IsNullOrEmpty(FullName) ? UserName ?? Email ?? base.ToString() : FullName;
        }
    }
}
