using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductApplication.src.models;

namespace ProductApplication.src.services
{
    public class ProductService
    {
        private List<Product> _products = new List<Product>();

        public ProductService()
        {
            _products.Add(new Product { Id = 1, Name = "Mask", Description = "Description for Mask", Price = 50.99m });
            _products.Add(new Product { Id = 2, Name = "Cream", Description = "Description for Cream", Price = 20.00m });
            _products.Add(new Product { Id = 3, Name = "Serum", Description = "Description for Serum", Price = 39.00m });
        }

        public List<Product> GetProducts()
        {
            return _products;
        }

        public List<Product> GetProductsOrderedByPrice()
        {
            return _products.OrderBy(p => p.Price).ToList();
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }


    }
}
