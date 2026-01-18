using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace OtakuOrbit.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be 2-100 characters")]
        [Display(Name = "Category Name")]
        public string Name { get; set; }

        // Description is OPTIONAL (no [Required])
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Display(Name = "Font Awesome Icon")]
        [StringLength(50)]
        public string? IconClass { get; set; } = "fa-solid fa-tag";

        // Navigation property – IGNORE during model binding/validation
        [ValidateNever]
        public ICollection<Product>? Products { get; set; } = new List<Product>();
    }
}
