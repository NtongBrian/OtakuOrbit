using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtakuOrbit.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public string SessionId { get; set; }  // For anonymous users

        public int? CustomerId { get; set; }  // Nullable for guests

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; } = 1;

        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Not stored in DB - calculated property
        [NotMapped]
        public decimal TotalPrice => Product?.Price * Quantity ?? 0;
    }
}