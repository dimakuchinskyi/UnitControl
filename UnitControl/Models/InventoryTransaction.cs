using System.ComponentModel.DataAnnotations;

namespace UnitControl.Models
{
    public class InventoryTransaction
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public int Change { get; set; }

        [Required]
        [StringLength(200)]
        public string Reason { get; set; } = null!;

        public string? CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public override string ToString() => $"{ProductId}: {Change} at {CreatedAt}";
    }
}
