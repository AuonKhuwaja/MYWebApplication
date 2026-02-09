using MYWebApplication.DBConnection;
using MYWebApplication.Model;
using MYWebApplication.Repository.Interface;

namespace MYWebApplication.Repository.Implementation
{
    public class ProductRepository:IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) {
            _context = context;
        }

        public void CreateProduct(Products product)
        {
           _context.Products.Add(product);
              _context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
           var product=_context.Products.Where(x=>x.ProductID==id).FirstOrDefault();
            if (product != null) { 
                product.flgDelete = true;
                
                _context.SaveChanges();
            }

        }

        public IEnumerable<Products> GetAllProducts()
        {
            var list=_context.Products.Where(x=>x.flgDelete==false).ToList();

            return list;    
        }

        public Products GetProductById(int id)
        {
           var product= _context.Products.Where(x => x.ProductID==id).FirstOrDefault(); 
            return product;

        }

        public void UpdateProduct(Products product)
        {
          var productup=_context.Products.Where(x=>x.ProductID==product.ProductID).FirstOrDefault();
            if (productup != null) {
                productup.ProductName=product.ProductName;
                productup.Description=product.Description;
                productup.Price=product.Price;
                productup.StockQuantity=product.StockQuantity;
                productup.UpdatedAt=DateTime.Now;
                _context.Update(productup);
                _context.SaveChanges();

            }
        }
    }
}
