using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShoppingCartWebForm.Models
{
    public class Order
    {
        public Order()
        {
            Items = new List<OrderItem>();
        }

        [Key]
        public int OrderId { get; set; }

        [Required]
        [StringLength(80)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(120)]
        public string CustomerEmail { get; set; }

        [Required]
        [StringLength(20)]
        public string CustomerPhone { get; set; }

        [Required]
        [StringLength(220)]
        public string ShippingAddress { get; set; }

        [Required]
        [StringLength(60)]
        public string ShippingCity { get; set; }

        public DateTime CreatedAt { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Taxes { get; set; }

        public decimal Total { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; }
    }
}
