using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Data
{
    public class ProductRepository : IProductRepository
    {
        public IList<Product> GetAll()
        {
            using (var context = new ShoppingCartContext())
            {
                return context.Products
                    .AsNoTracking()
                    .OrderBy(product => product.Category)
                    .ThenBy(product => product.Name)
                    .ToList();
            }
        }

        public Product GetById(int productId)
        {
            using (var context = new ShoppingCartContext())
            {
                return context.Products
                    .AsNoTracking()
                    .FirstOrDefault(product => product.ProductId == productId);
            }
        }

        public void DecreaseStock(int productId, int quantity)
        {
            using (var context = new ShoppingCartContext())
            {
                var product = context.Products.FirstOrDefault(item => item.ProductId == productId);

                if (product == null)
                {
                    throw new InvalidOperationException("El producto ya no existe.");
                }

                if (quantity > product.Stock)
                {
                    throw new InvalidOperationException("No hay suficiente stock para completar el pedido.");
                }

                product.Stock -= quantity;
                context.SaveChanges();
            }
        }
    }
}
