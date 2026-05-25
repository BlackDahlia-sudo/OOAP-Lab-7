namespace MoneyTransfer.Handlers
{
    public class TransferRequest
    {
        public string Recipient { get; set; }
        public double Amount { get; set; }

        public TransferRequest(string recipient, double amount)
        {
            Recipient = recipient;
            Amount = amount;
        }
    }
}
