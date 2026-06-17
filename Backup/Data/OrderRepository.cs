using System.Linq;
using Microsoft.EntityFrameworkCore;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Data
{
    public class OrderRepository : IOrderRepository
    {
        public Order Add(Order order)
        {
            using (var context = new ShoppingCartContext())
            {
                context.Orders.Add(order);
                context.SaveChanges();
                return order;
            }
        }

        public Order GetById(int orderId)
        {
            using (var context = new ShoppingCartContext())
            {
                return context.Orders
                    .Include(order => order.Items)
                    .FirstOrDefault(order => order.OrderId == orderId);
            }
        }
    }
}
