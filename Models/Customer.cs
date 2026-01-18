using System.ComponentModel.DataAnnotations;

namespace OtakuOrbit.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        public ICollection<Order>? Orders { get; set; } = new List<Order>();
    }
}