using System.ComponentModel.DataAnnotations;

namespace OtakuOrbit.Models
{
    public class ContactViewModel
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; }

        [Phone, Display(Name = "Phone (optional)")]
        public string? Phone { get; set; }

        [Required, StringLength(500)]
        public string Message { get; set; }
    }
}
