using CustomerApi.Models;
using System.Collections.Generic;

namespace CustomerApi.Services
{
    public interface ICustomerService
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        Customer Add(Customer customer);
        bool Update(int id, Customer newCustomer);
        bool Delete(int id);
    }
}
