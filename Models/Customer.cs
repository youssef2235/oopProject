using LabSubscriptions.Interfaces;
using System;

namespace LabSubscriptions.Models
{
    public class Customer
    {
        public string Name { get; set; }
        public ISubscription Subscription { get; set; }

        public void ShowCustomerInfo()
        {
            Console.WriteLine($"\nCustomer: {Name}");
            Subscription.ShowDetails();
        }
    }
}
