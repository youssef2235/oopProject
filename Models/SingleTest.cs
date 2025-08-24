using LabSubscriptions.Interfaces;
using System;

namespace LabSubscriptions.Models
{
    public class SingleTest : ISubscription
    {
        public string TestName { get; set; }
        public decimal TestPrice { get; set; }

        public string Name => $"Single Test: {TestName}";
        public decimal Price => TestPrice;

        public void ShowDetails()
        {
            Console.WriteLine($"{Name} - Price: {Price} EGP");
        }
    }
}
