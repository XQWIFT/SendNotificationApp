using SendNotificationApp.Classes;
using SendNotificationApp.Interfaces;

namespace SendNotificationApp.Forms
{
    public partial class SendNotificationForm : Form
    {
        private readonly ILogger _logger;
        private readonly INotificationService _smsService;
        private readonly INotificationService _emailService;
        private readonly INotificationService _pushService;

        private int count = 0;

        public SendNotificationForm(ILogger logger, INotificationService smsService, INotificationService emailService, INotificationService pushService)
        {
            _logger = logger;
            _smsService = smsService;
            _emailService = emailService;
            _pushService = pushService;

            InitializeComponent();

            buttonOfSendNotification.Enabled = false;
            pictureBox.Visible = false;

            comboBoxOfNotification.TextChanged += isAllFieldsCompleted!;
            textBoxOfMessage.TextChanged += isAllFieldsCompleted!;
            comboBoxOfNotification.SelectedValueChanged += selectedCombo!;
            labelOfNotification.Click += Click_Label!;
        }

        private void isAllFieldsCompleted(object sender, EventArgs e)
        {
            var isCompleted = (comboBoxOfNotification.Text != null);

            buttonOfSendNotification.Enabled = isCompleted;
        }

        private void selectedCombo(object sender, EventArgs e)
        {
            var message = textBoxOfMessage.Text;
            var selectedType = comboBoxOfNotification.Text;

            AppendLog($"[INFO] Ваш выбор сервиса для отправки уведомлений: {selectedType}");
        }

        private void buttonOfSendNotification_Click(object sender, EventArgs e)
        {
            var message = textBoxOfMessage.Text;
            var selectedType = comboBoxOfNotification.Text;

            if (string.IsNullOrWhiteSpace(message))
            {
                var errorMsg = "Ошибка: сообщение не может быть пустым.";
                _logger.LogError(errorMsg);
                AppendLog($"[ERROR] {errorMsg}");
                MessageBox.Show(errorMsg, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var usedMessage = message.ToLower();

            if (usedMessage == "зайчик")
            {
                var file = File.ReadAllLines("Files/rabbit.txt");
                foreach (var line in file)
                {
                    richTextBox.AppendText($"{line}\n");
                    richTextBox.ScrollToCaret();
                }
            }
            else if (usedMessage == "сердечки")
            {
                var file = File.ReadAllLines("Files/hearts.txt");
                foreach (var line in file)
                {
                    richTextBox.AppendText($"{line}\n");
                    richTextBox.ScrollToCaret();
                }
            }
            else if (usedMessage == "лайки")
            {
                var file = File.ReadAllLines("Files/like.txt");
                foreach (var line in file)
                {
                    richTextBox.AppendText($"{line}\n");
                    richTextBox.ScrollToCaret();
                }
            }
            else if (usedMessage == "мяу")
            {
                var file = File.ReadAllLines("Files/cat.txt");
                foreach (var line in file)
                {
                    richTextBox.AppendText($"{line}\n");
                    richTextBox.ScrollToCaret();
                }
            }
            else if (usedMessage == "гонка")
            {
                var file = File.ReadAllLines("Files/bike.txt");
                foreach (var line in file)
                {
                    richTextBox.AppendText($"{line}\n");
                    richTextBox.ScrollToCaret();
                }
            }

            textBoxOfMessage.Clear();

            try
            {
                switch (selectedType)
                {
                    case "SMS":
                        _smsService.Send(message);
                        AppendLog($"[{Resources.SmsService}] отправлено: {message}");
                        return;
                    case "Email":
                        _emailService.Send(message);
                        AppendLog($"[{Resources.EmailService}] отправлено: {message}");
                        return;
                    case "Push":
                        _pushService.Send(message);
                        AppendLog($"[{Resources.PushService}] отправлено: {message}");
                        return;
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"Исключение при отправке через {selectedType}: {ex.Message}";
                _logger.LogError(errorMsg);
                AppendLog($"[ERROR] {errorMsg}");
                MessageBox.Show(errorMsg, "Ошибка отправки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AppendLog(string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            richTextBox.AppendText($"{line}\n");
            richTextBox.ScrollToCaret();
        }

        private void Click_Label(object sender, EventArgs e)
        {
            count += 1;

            if (count == 5)
            {
                pictureBox.Image = Image.FromFile("Files/photo.jpg");
                pictureBox.Visible = true;
            }
            else if (count == 10)
            {
                pictureBox.Visible = false;
                count = 0;
            }
        }
    }
}
