using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingCartWebForm.Data;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Business
{
    public class CartService
    {
        private const string CartSessionKey = "ShoppingCart.Items";
        private readonly IProductRepository productRepository;

        public CartService(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public CartSummary ObtenerResumen()
        {
            return new CartSummary
            {
                Items = ObtenerCarrito()
                    .Select(item => item)
                    .ToList()
            };
        }

        public void AgregarProducto(int productId, int quantity)
        {
            if (quantity < 1)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.");
            }

            var product = productRepository.GetById(productId);
            ValidarProducto(product);

            var cart = ObtenerCarrito();
            var item = cart.FirstOrDefault(cartItem => cartItem.ProductId == productId);
            var requestedQuantity = quantity + (item == null ? 0 : item.Quantity);

            ValidarStock(product, requestedQuantity);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    Stock = product.Stock,
                    ImageUrl = product.ImageUrl
                });
                return;
            }

            item.Quantity = requestedQuantity;
            item.UnitPrice = product.Price;
            item.Stock = product.Stock;
            item.ImageUrl = product.ImageUrl;
        }

        public void ActualizarCantidad(int productId, int quantity)
        {
            var cart = ObtenerCarrito();
            var item = cart.FirstOrDefault(cartItem => cartItem.ProductId == productId);

            if (item == null)
            {
                return;
            }

            if (quantity <= 0)
            {
                cart.Remove(item);
                return;
            }

            var product = productRepository.GetById(productId);
            ValidarProducto(product);
            ValidarStock(product, quantity);

            item.Quantity = quantity;
            item.UnitPrice = product.Price;
            item.Stock = product.Stock;
            item.ImageUrl = product.ImageUrl;
        }

        public void EliminarProducto(int productId)
        {
            var cart = ObtenerCarrito();
            var item = cart.FirstOrDefault(cartItem => cartItem.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
            }
        }

        public void Vaciar()
        {
            ObtenerCarrito().Clear();
        }

        private static void ValidarProducto(Product product)
        {
            if (product == null || !product.IsActive)
            {
                throw new InvalidOperationException("El producto seleccionado no esta disponible.");
            }
        }

        private static void ValidarStock(Product product, int quantity)
        {
            if (quantity > product.Stock)
            {
                throw new InvalidOperationException("Solo hay " + product.Stock + " unidades disponibles de " + product.Name + ".");
            }
        }

        private static List<CartItem> ObtenerCarrito()
        {
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;

            if (session == null)
            {
                throw new InvalidOperationException("No se pudo acceder a la sesion del carrito.");
            }

            var cart = session[CartSessionKey] as List<CartItem>;

            if (cart == null)
            {
                // El carrito vive en Session porque es informacion temporal del visitante, no catalogo.
                cart = new List<CartItem>();
                session[CartSessionKey] = cart;
            }

            return cart;
        }
    }
}
