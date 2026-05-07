using SendNotificationApp.Interfaces;

namespace SendNotificationApp.Classes
{
    internal class PushNotificationService(ILogger logger) : INotificationService
    {
        private readonly ILogger _logger = logger;
        public string ServiceName { get; set; } = Resources.PushService;

        public void Send(string message)
        {
            _logger.Log($"[{ServiceName}] Отправлено: {message}");
        }
    }
}
