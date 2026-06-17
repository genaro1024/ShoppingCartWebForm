using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Data
{
    public interface IOrderRepository
    {
        Order Add(Order order);

        Order GetById(int orderId);
    }
}
