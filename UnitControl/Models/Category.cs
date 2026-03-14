using System.ComponentModel.DataAnnotations;

namespace UnitControl.Models
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public Guid? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }

        public ICollection<Product>? Products { get; set; }

        public override string ToString() => Name;
    }
}
