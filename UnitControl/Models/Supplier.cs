using System.ComponentModel.DataAnnotations;

namespace UnitControl.Models
{
    public class Supplier
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [EmailAddress]
        public string? ContactEmail { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public ICollection<Product>? SuppliedProducts { get; set; }

        public override string ToString() => Name;
    }
}
