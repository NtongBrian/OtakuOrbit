using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace OtakuOrbit.Models
{
    public class Product
    {
        public int Id { get; set; }

        // REQUIRED FIELDS
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(200, MinimumLength = 3)]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 2000 characters")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be between $0.01 and $10,000")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [ValidateNever]
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Display(Name = "Anime Series")]
        public int? AnimeSeriesId { get; set; }

        [ValidateNever]
        [ForeignKey("AnimeSeriesId")]
        public AnimeSeries? AnimeSeries { get; set; }

        [Required(ErrorMessage = "Product type is required")]
        [Display(Name = "Product Type")]
        [StringLength(50)]
        public string ProductType { get; set; } = string.Empty;

        // OPTIONAL FIELDS (no longer "required")
        [Display(Name = "Size")]
        [StringLength(20)]
        public string? Size { get; set; }

        [Display(Name = "Color")]
        [StringLength(50)]
        public string? Color { get; set; }

        [Display(Name = "Material")]
        [StringLength(100)]
        public string? Material { get; set; }

        [Display(Name = "Brand/Manufacturer")]
        [StringLength(100)]
        public string? Manufacturer { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, 1000, ErrorMessage = "Stock must be between 0 and 1000")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Display(Name = "Image URL")]
        [DataType(DataType.ImageUrl)]
        public string ImageUrl { get; set; } = "/images/default-product.png";

        [Display(Name = "Is Featured?")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Is Limited Edition?")]
        public bool IsLimitedEdition { get; set; }

        [Display(Name = "Is Pre-Order?")]
        public bool IsPreOrder { get; set; }

        [Display(Name = "Release Date")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Created Date")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // For file upload – OPTIONAL and ignored by validation
        [NotMapped]
        [Display(Name = "Product Image")]
        [ValidateNever]
        public IFormFile? ImageFile { get; set; }
    }
}
