using System.Collections.Generic;
using System.Linq;
using ShoppingCartWebForm.Data;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Business
{
    public class ProductService
    {
        private readonly IProductRepository productRepository;

        public ProductService(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public IList<Product> ObtenerProductosDisponibles()
        {
            // La capa de negocio decide que productos se muestran; el repositorio solo trae datos.
            return productRepository.GetAll()
                .Where(product => product.IsActive)
                .ToList();
        }
    }
}
