using MYWebApplication.Model;

namespace MYWebApplication.Service.Interface
{
    public interface IProductService
    {
        void CreateProduct(Products product);
        IEnumerable<Products> GetAllProducts();
        Products GetProductById(int id);

        void UpdateProduct(Products product);
        void DeleteProduct(int id);

    }
}
