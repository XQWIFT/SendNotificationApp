namespace SendNotificationApp.Forms
{
    partial class SendNotificationForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonOfSendNotification = new Button();
            textBoxOfMessage = new TextBox();
            comboBoxOfNotification = new ComboBox();
            labelOfMessage = new Label();
            labelOfChooseTypeNotification = new Label();
            tableLayoutPanel = new TableLayoutPanel();
            labelOfNotification = new Label();
            richTextBox = new RichTextBox();
            pictureBox = new PictureBox();
            tableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // buttonOfSendNotification
            // 
            buttonOfSendNotification.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonOfSendNotification.FlatStyle = FlatStyle.Flat;
            buttonOfSendNotification.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonOfSendNotification.Location = new Point(134, 270);
            buttonOfSendNotification.Name = "buttonOfSendNotification";
            buttonOfSendNotification.Size = new Size(710, 71);
            buttonOfSendNotification.TabIndex = 0;
            buttonOfSendNotification.Text = "Отправить уведомление";
            buttonOfSendNotification.UseVisualStyleBackColor = true;
            buttonOfSendNotification.Click += buttonOfSendNotification_Click;
            // 
            // textBoxOfMessage
            // 
            textBoxOfMessage.Dock = DockStyle.Fill;
            textBoxOfMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxOfMessage.Location = new Point(457, 93);
            textBoxOfMessage.Name = "textBoxOfMessage";
            textBoxOfMessage.Size = new Size(448, 39);
            textBoxOfMessage.TabIndex = 1;
            // 
            // comboBoxOfNotification
            // 
            comboBoxOfNotification.Dock = DockStyle.Fill;
            comboBoxOfNotification.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxOfNotification.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            comboBoxOfNotification.FormattingEnabled = true;
            comboBoxOfNotification.Items.AddRange(new object[] { "Email", "SMS", "Push" });
            comboBoxOfNotification.Location = new Point(457, 3);
            comboBoxOfNotification.Name = "comboBoxOfNotification";
            comboBoxOfNotification.Size = new Size(448, 40);
            comboBoxOfNotification.TabIndex = 2;
            // 
            // labelOfMessage
            // 
            labelOfMessage.Dock = DockStyle.Top;
            labelOfMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelOfMessage.Location = new Point(3, 90);
            labelOfMessage.Name = "labelOfMessage";
            labelOfMessage.Size = new Size(448, 38);
            labelOfMessage.TabIndex = 4;
            labelOfMessage.Text = "Введите сообщение";
            labelOfMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelOfChooseTypeNotification
            // 
            labelOfChooseTypeNotification.AutoSize = true;
            labelOfChooseTypeNotification.Dock = DockStyle.Top;
            labelOfChooseTypeNotification.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelOfChooseTypeNotification.Location = new Point(3, 0);
            labelOfChooseTypeNotification.Name = "labelOfChooseTypeNotification";
            labelOfChooseTypeNotification.Size = new Size(448, 32);
            labelOfChooseTypeNotification.TabIndex = 5;
            labelOfChooseTypeNotification.Text = "Выберите тип уведомления";
            labelOfChooseTypeNotification.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel.AutoSize = true;
            tableLayoutPanel.ColumnCount = 2;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel.Controls.Add(textBoxOfMessage, 1, 1);
            tableLayoutPanel.Controls.Add(comboBoxOfNotification, 1, 0);
            tableLayoutPanel.Controls.Add(labelOfMessage, 0, 1);
            tableLayoutPanel.Controls.Add(labelOfChooseTypeNotification, 0, 0);
            tableLayoutPanel.Location = new Point(35, 76);
            tableLayoutPanel.Margin = new Padding(3, 10, 3, 10);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 2;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel.Size = new Size(908, 181);
            tableLayoutPanel.TabIndex = 6;
            // 
            // labelOfNotification
            // 
            labelOfNotification.Dock = DockStyle.Top;
            labelOfNotification.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelOfNotification.Location = new Point(0, 0);
            labelOfNotification.Name = "labelOfNotification";
            labelOfNotification.Size = new Size(975, 45);
            labelOfNotification.TabIndex = 4;
            labelOfNotification.Text = "Уведомления";
            labelOfNotification.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // richTextBox
            // 
            richTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox.BorderStyle = BorderStyle.FixedSingle;
            richTextBox.Location = new Point(35, 397);
            richTextBox.Name = "richTextBox";
            richTextBox.ReadOnly = true;
            richTextBox.Size = new Size(908, 361);
            richTextBox.TabIndex = 7;
            richTextBox.TabStop = false;
            richTextBox.Text = "";
            // 
            // pictureBox
            // 
            pictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox.Location = new Point(28, 394);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(922, 368);
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox.TabIndex = 8;
            pictureBox.TabStop = false;
            pictureBox.Visible = false;
            // 
            // SendNotificationForm
            // 
            AcceptButton = buttonOfSendNotification;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(975, 770);
            Controls.Add(pictureBox);
            Controls.Add(richTextBox);
            Controls.Add(labelOfNotification);
            Controls.Add(tableLayoutPanel);
            Controls.Add(buttonOfSendNotification);
            MinimumSize = new Size(997, 826);
            Name = "SendNotificationForm";
            Text = "Отправка уведомлений";
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOfSendNotification;
        private TextBox textBoxOfMessage;
        private ComboBox comboBoxOfNotification;
        private Label labelOfMessage;
        private Label labelOfChooseTypeNotification;
        private TableLayoutPanel tableLayoutPanel;
        private Label labelOfNotification;
        private RichTextBox richTextBox;
        private PictureBox pictureBox;
    }
}
