namespace SendNotificationApp.Interfaces
{
    public interface INotificationService
    {
        string ServiceName { get; set; }
        void Send(string message);
    }
}
