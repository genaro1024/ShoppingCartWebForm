using System.Collections.Generic;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Data
{
    public interface IProductRepository
    {
        IList<Product> GetAll();

        Product GetById(int productId);

        void DecreaseStock(int productId, int quantity);
    }
}
