namespace MoneyTransfer.Handlers
{
    public class PayPalHandler : BaseTransferHandler
    {
        private const double MaxAmount = 1000;

        public override string Handle(TransferRequest request)
        {
            if (request.Amount <= MaxAmount)
            {
                return $"[PayPal] переказано {request.Amount}₴ отримувачу \"{request.Recipient}\".";
            }

            string log = $"[PayPal] сума {request.Amount}₴ перевищує ліміт ({MaxAmount}₴). Передаємо далі...\n";
            return log + base.Handle(request);
        }
    }
}
