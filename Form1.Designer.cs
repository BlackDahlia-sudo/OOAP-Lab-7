namespace MoneyTransfer
{
    partial class MoneyTransfer
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblRecipient;
        private Label lblAmount;
        private Label lblLog;
        private TextBox txtRecipient;
        private TextBox txtAmount;
        private TextBox txtLog;
        private Button btnSend;
        private Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblRecipient = new Label();
            lblAmount = new Label();
            lblLog = new Label();
            txtRecipient = new TextBox();
            txtAmount = new TextBox();
            txtLog = new TextBox();
            btnSend = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblRecipient
            // 
            lblRecipient.Font = new Font("JetBrains Mono", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblRecipient.Location = new Point(20, 20);
            lblRecipient.Name = "lblRecipient";
            lblRecipient.Size = new Size(100, 23);
            lblRecipient.TabIndex = 0;
            lblRecipient.Text = "Отримувач";
            // 
            // lblAmount
            // 
            lblAmount.Location = new Point(20, 58);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(100, 23);
            lblAmount.TabIndex = 2;
            lblAmount.Text = "Сума";
            // 
            // lblLog
            // 
            lblLog.Location = new Point(20, 120);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(200, 23);
            lblLog.TabIndex = 6;
            lblLog.Text = "Логи";
            // 
            // txtRecipient
            // 
            txtRecipient.Location = new Point(120, 17);
            txtRecipient.Name = "txtRecipient";
            txtRecipient.Size = new Size(234, 27);
            txtRecipient.TabIndex = 1;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(120, 55);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(234, 27);
            txtAmount.TabIndex = 3;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(30, 30, 30);
            txtLog.Font = new Font("JetBrains Mono", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtLog.ForeColor = Color.FromArgb(200, 255, 200);
            txtLog.Location = new Point(20, 146);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(460, 265);
            txtLog.TabIndex = 7;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(360, 17);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(120, 30);
            btnSend.TabIndex = 4;
            btnSend.Text = "Переказати";
            btnSend.Click += btnSend_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(360, 51);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 30);
            btnClear.TabIndex = 5;
            btnClear.Text = "Очистити лог";
            btnClear.Click += btnClear_Click;
            // 
            // MoneyTransfer
            // 
            ClientSize = new Size(502, 423);
            Controls.Add(lblRecipient);
            Controls.Add(txtRecipient);
            Controls.Add(lblAmount);
            Controls.Add(txtAmount);
            Controls.Add(btnSend);
            Controls.Add(btnClear);
            Controls.Add(lblLog);
            Controls.Add(txtLog);
            Font = new Font("JetBrains Mono", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MoneyTransfer";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Переказ коштів";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
