using System;
using System.ComponentModel.DataAnnotations;

namespace ShoppingCartWebForm.Models
{
    [Serializable]
    public class CartItem
    {
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Range(0.01, 9999.99)]
        public decimal UnitPrice { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; }

        public int Stock { get; set; }

        public string ImageUrl { get; set; }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }
    }
}
