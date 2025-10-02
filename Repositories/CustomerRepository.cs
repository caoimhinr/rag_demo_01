using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Models;

namespace DataAccessLayer.Repositories
{
    public class CustomerRepository
    {
        private readonly List<Customer> _customers = new();

        public IEnumerable<Customer> GetAll() => _customers;

        public Customer? GetById(Guid id) => _customers.FirstOrDefault(c => c.Id == id);

        public void Add(Customer customer)
        {
            _customers.Add(customer);
        }

        public void Update(Customer customer)
        {
            var existing = GetById(customer.Id);
            if (existing != null)
            {
                _customers.Remove(existing);
                customer.UpdatedAt = DateTime.UtcNow;
                _customers.Add(customer);
            }
        }

        public void Delete(Guid id)
        {
            var customer = GetById(id);
            if (customer != null)
                _customers.Remove(customer);
        }
    }
}