namespace LabSubscriptions.Models
{
    public class QuarterlySubscription : SubscriptionPackage
    {
        public QuarterlySubscription()
        {
            Name = "Quarterly Subscription";
            DurationMonths = 3;
            Price = 1200;
        }
    }
}
