using System;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;

class Program
{
    static void Main()
    {
        var customerRepo = new CustomerRepository();
        var companyRepo = new CompanyRepository();
        var productRepo = new ProductRepository();

        var company = new Company { Name = "TechCorp", Industry = "Software" };
        companyRepo.Add(company);

        var customer = new Customer { Name = "Alice", Email = "alice@example.com", CompanyId = company.Id };
        customerRepo.Add(customer);

        var product = new Product { Name = "Laptop", Price = 999.99m, Stock = 10 };
        productRepo.Add(product);

        foreach (var c in customerRepo.GetAll())
            Console.WriteLine($"Customer: {c.Name}, Email: {c.Email}");

        foreach (var co in companyRepo.GetAll())
            Console.WriteLine($"Company: {co.Name}, Industry: {co.Industry}");

        foreach (var p in productRepo.GetAll())
            Console.WriteLine($"Product: {p.Name}, Price: {p.Price:C}, Stock: {p.Stock}");
    }
}