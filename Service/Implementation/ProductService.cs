using MYWebApplication.Model;
using MYWebApplication.Repository.Implementation;
using MYWebApplication.Repository.Interface;
using MYWebApplication.Service.Interface;

namespace MYWebApplication.Service.Implementation
{
    public class ProductService : IProductService
    {
        private IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public void CreateProduct(Products product)
        {
           _productRepository.CreateProduct(product);
        }

        public void DeleteProduct(int id)
        {
            _productRepository.DeleteProduct(id);
        }

        public IEnumerable<Products> GetAllProducts()
        {
            var productlist= _productRepository.GetAllProducts();
            if (productlist!=null)
            {
                return productlist;
            }
            return null;

        }

        public Products GetProductById(int id)
        {
            var product=_productRepository.GetProductById(id);
            if (product != null)
            {
                return product;
            }
            return null; 
        }

        public void UpdateProduct(Products product)
        {
             _productRepository.UpdateProduct(product);
        }
    }
}
