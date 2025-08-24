using LabSubscriptions.Models;
using System.Collections.Generic;

namespace LabSubscriptions.Services
{
    public class LabService : ILabService
    {
        private readonly List<Customer> _customers;

        public LabService()
        {
            _customers = new List<Customer>();
        }

        public void AddCustomer(Customer customer)
        {
            _customers.Add(customer);
        }

        public void ShowAllCustomers()
        {
            foreach (var c in _customers)
            {
                c.ShowCustomerInfo();
            }
        }
    }
}
