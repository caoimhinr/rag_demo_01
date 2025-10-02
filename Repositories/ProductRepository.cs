using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Models;

namespace DataAccessLayer.Repositories
{
    public class ProductRepository
    {
        private readonly List<Product> _products = new();

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(Guid id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing != null)
            {
                _products.Remove(existing);
                product.UpdatedAt = DateTime.UtcNow;
                _products.Add(product);
            }
        }

        public void Delete(Guid id)
        {
            var product = GetById(id);
            if (product != null)
                _products.Remove(product);
        }
    }
}