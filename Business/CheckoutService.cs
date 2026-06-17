using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ShoppingCartWebForm.Data;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Business
{
    public class CheckoutService
    {
        private readonly IProductRepository productRepository;
        private readonly IOrderRepository orderRepository;
        private readonly CartService cartService;

        public CheckoutService()
            : this(new ProductRepository(), new OrderRepository())
        {
        }

        public CheckoutService(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            this.productRepository = productRepository;
            this.orderRepository = orderRepository;
            cartService = new CartService(productRepository);
        }

        public Order CrearPedido(CustomerInfo customerInfo)
        {
            ValidarCliente(customerInfo);

            var summary = cartService.ObtenerResumen();

            if (!summary.Items.Any())
            {
                throw new InvalidOperationException("El carrito esta vacio.");
            }

            foreach (var item in summary.Items)
            {
                var product = productRepository.GetById(item.ProductId);

                if (product == null || !product.IsActive || product.Stock < item.Quantity)
                {
                    throw new InvalidOperationException("Revisa el carrito: " + item.ProductName + " ya no tiene suficiente stock.");
                }
            }

            var order = new Order
            {
                CustomerName = customerInfo.FullName,
                CustomerEmail = customerInfo.Email,
                CustomerPhone = customerInfo.Phone,
                ShippingAddress = customerInfo.Address,
                ShippingCity = customerInfo.City,
                CreatedAt = DateTime.Now,
                Subtotal = summary.Subtotal,
                Taxes = summary.Taxes,
                Total = summary.Total,
                Items = summary.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    LineTotal = item.LineTotal
                }).ToList()
            };

            orderRepository.Add(order);

            foreach (var item in summary.Items)
            {
                productRepository.DecreaseStock(item.ProductId, item.Quantity);
            }

            cartService.Vaciar();
            return order;
        }

        private static void ValidarCliente(CustomerInfo customerInfo)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(customerInfo, null, null);

            if (!Validator.TryValidateObject(customerInfo, context, results, true))
            {
                throw new ValidationException(string.Join(" ", results.Select(result => result.ErrorMessage)));
            }
        }
    }
}
