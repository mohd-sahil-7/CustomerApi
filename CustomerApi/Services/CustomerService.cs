using System.Collections.Generic;
using System.Linq;
using CustomerApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CustomerApi.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly List<Customer> _customers = new();
        private int _nextId = 1;

        public List<Customer> GetAll()
        {
            return _customers;
        }

        public Customer GetById(int id)
        {
            return _customers.FirstOrDefault(cus => cus.Id == id);
        }

        public Customer Add(Customer customer)
        {
            customer.Id = _nextId++;
            _customers.Add(customer);
            return customer;
        }

        public bool Update(int id, Customer newCustomer)
        {
            Customer exist = GetById(id);
            if (exist == null) return false;

            exist.Name = newCustomer.Name;
            exist.Age = newCustomer.Age;
            exist.Email = newCustomer.Email;
            exist.Phone = newCustomer.Phone;

            return true;
        }

        public bool Delete(int id)
        {
            Customer customer = GetById(id);
            if (customer == null) return false;

            _customers.Remove(customer);
            return true;
        }
    }
}
