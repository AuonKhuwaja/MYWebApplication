using MYWebApplication.Model;

namespace MYWebApplication.Repository.Interface
{
    public interface IProductRepository
    {
        void CreateProduct(Products product);
        IEnumerable<Products> GetAllProducts();
        Products GetProductById(int id);
        void UpdateProduct(Products product);
        void DeleteProduct(int id);


    }
}
