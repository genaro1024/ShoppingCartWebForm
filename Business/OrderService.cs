using ShoppingCartWebForm.Data;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Business
{
    public class OrderService
    {
        private readonly IOrderRepository orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }

        public Order ObtenerPedido(int orderId)
        {
            return orderRepository.GetById(orderId);
        }
    }
}
