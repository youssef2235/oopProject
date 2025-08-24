namespace LabSubscriptions.Models
{
    public class MonthlySubscription : SubscriptionPackage
    {
        public MonthlySubscription()
        {
            Name = "Monthly Subscription";
            DurationMonths = 1;
            Price = 500;
        }
    }
}
