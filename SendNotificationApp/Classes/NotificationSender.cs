using SendNotificationApp.Interfaces;

namespace SendNotificationApp.Classes
{
    internal class NotificationSender(INotificationService service)
    {
        private readonly INotificationService _service = service;

        public void Send(string message)
        {
            _service.Send(message);
        }
    }
}
