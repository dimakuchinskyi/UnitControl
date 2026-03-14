using System.ComponentModel.DataAnnotations;

namespace UnitControl.Models
{
    public class Location
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Product>? StoredProducts { get; set; }

        public override string ToString() => Code;
    }
}
