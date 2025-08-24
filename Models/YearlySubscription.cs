namespace LabSubscriptions.Models
{
    public class YearlySubscription : SubscriptionPackage
    {
        public YearlySubscription()
        {
            Name = "Yearly Subscription";
            DurationMonths = 12;
            Price = 4000;
        }
    }
}
