using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OtakuOrbit.Models
{
    public class AnimeSeries
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Anime title is required")]
        [StringLength(200, MinimumLength = 2)]
        [Display(Name = "Anime Title")]
        public string Title { get; set; }

        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Range(1900, 2100, ErrorMessage = "Please enter a valid year")]
        [Display(Name = "Release Year")]
        public int? ReleaseYear { get; set; }

        [StringLength(100)]
        public string Studio { get; set; }

        // OPTIONAL
        [Display(Name = "Banner Image URL")]
        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; }

        // Navigation property
        public ICollection<Product> Products { get; set; }
    }
}