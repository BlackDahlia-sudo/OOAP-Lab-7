using MoneyTransfer.Handlers;

namespace MoneyTransfer
{
    public partial class MoneyTransfer : Form
    {
        public MoneyTransfer()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRecipient.Text))
            {
                MessageBox.Show("Введіть ім'я отримувача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtAmount.Text, out double amount) || amount <= 0)
            {
                MessageBox.Show("Введіть коректну суму (більше 0).", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var paypal = new PayPalHandler();
            var western = new WesternUnionHandler();
            var bank = new BankTransferHandler();

            paypal.SetNext(western).SetNext(bank);

            var request = new TransferRequest(txtRecipient.Text.Trim(), amount);
            string result = paypal.Handle(request);

            txtLog.AppendText($"Запит: {amount}₴ → \"{request.Recipient}\"\r\n");
            txtLog.AppendText(result.Replace("\n", "\r\n") + "\r\n");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }
    }
}
