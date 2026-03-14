using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnitControl.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [StringLength(50)]
        public string? SKU { get; set; }

        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public int QuantityOnHand { get; set; }

        public int ReorderLevel { get; set; }

        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }

        public Guid? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public Guid? LocationId { get; set; }
        public Location? Location { get; set; }

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public override string ToString()
        {
            return $"{Name} (SKU: {SKU}) - Qty: {QuantityOnHand}";
        }
    }
}
