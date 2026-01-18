using System.ComponentModel.DataAnnotations;

namespace OtakuOrbit.Models
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        public string Name { get; set; }
    }
}