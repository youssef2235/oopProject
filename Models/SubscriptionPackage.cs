using LabSubscriptions.Interfaces;
using System;

namespace LabSubscriptions.Models
{
    public abstract class SubscriptionPackage : ISubscription
    {
        public string Name { get; protected set; }
        public decimal Price { get; protected set; }
        public int DurationMonths { get; protected set; }

        public virtual void ShowDetails()
        {
            Console.WriteLine($"{Name} - {DurationMonths} months - Price: {Price} EGP");
        }
    }
}
