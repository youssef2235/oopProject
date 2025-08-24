namespace LabSubscriptions.Interfaces
{
    public interface ISubscription
    {
        string Name { get; }
        decimal Price { get; }
        void ShowDetails();
    }
}
