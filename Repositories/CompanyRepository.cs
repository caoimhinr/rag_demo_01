using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Models;

namespace DataAccessLayer.Repositories
{
    public class CompanyRepository
    {
        private readonly List<Company> _companies = new();

        public IEnumerable<Company> GetAll() => _companies;

        public Company? GetById(Guid id) => _companies.FirstOrDefault(c => c.Id == id);

        public void Add(Company company)
        {
            _companies.Add(company);
        }

        public void Update(Company company)
        {
            var existing = GetById(company.Id);
            if (existing != null)
            {
                _companies.Remove(existing);
                company.UpdatedAt = DateTime.UtcNow;
                _companies.Add(company);
            }
        }

        public void Delete(Guid id)
        {
            var company = GetById(id);
            if (company != null)
                _companies.Remove(company);
        }
    }
}