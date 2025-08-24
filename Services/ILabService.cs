using LabSubscriptions.Models;

namespace LabSubscriptions.Services
{
    public interface ILabService
    {
        void AddCustomer(Customer customer);
        void ShowAllCustomers();
    }
}
