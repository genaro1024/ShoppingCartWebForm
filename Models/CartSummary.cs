using System.Collections.Generic;
using System.Linq;

namespace ShoppingCartWebForm.Models
{
    public class CartSummary
    {
        public CartSummary()
        {
            Items = new List<CartItem>();
        }

        public IList<CartItem> Items { get; set; }

        public decimal Subtotal
        {
            get { return Items.Sum(item => item.LineTotal); }
        }

        public decimal Taxes
        {
            get { return Subtotal * 0.13m; }
        }

        public decimal Total
        {
            get { return Subtotal + Taxes; }
        }

        public int TotalItems
        {
            get { return Items.Sum(item => item.Quantity); }
        }
    }
}
