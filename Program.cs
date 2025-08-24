using LabSubscriptions.Models;
using LabSubscriptions.Services;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace LabSubscriptions
{
    class Program
    {
        static void Main(string[] args)
        {
            // إعداد DI Container
            var serviceProvider = new ServiceCollection()
                .AddScoped<ILabService, LabService>()
                .BuildServiceProvider();

            var labService = serviceProvider.GetService<ILabService>();

            // إضافة العملاء
            labService.AddCustomer(new Customer
            {
                Name = "Ali",
                Subscription = new SingleTest { TestName = "Blood Test", TestPrice = 150 }
            });

            labService.AddCustomer(new Customer
            {
                Name = "Sara",
                Subscription = new MonthlySubscription()
            });

            labService.AddCustomer(new Customer
            {
                Name = "Omar",
                Subscription = new QuarterlySubscription()
            });

            labService.AddCustomer(new Customer
            {
                Name = "Mona",
                Subscription = new YearlySubscription()
            });

            // عرض كل العملاء
            labService.ShowAllCustomers();
        }
    }
}
