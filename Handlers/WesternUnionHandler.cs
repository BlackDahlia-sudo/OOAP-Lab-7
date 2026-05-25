namespace MoneyTransfer.Handlers
{
    public class WesternUnionHandler : BaseTransferHandler
    {
        private const double MaxAmount = 10000;

        public override string Handle(TransferRequest request)
        {
            if (request.Amount <= MaxAmount)
            {
                return $"[WesternUnion] переказано {request.Amount}₴ отримувачу \"{request.Recipient}\".";
            }

            string log = $"[WesternUnion] сума {request.Amount}₴ перевищує ліміт ({MaxAmount}₴). Передаємо далі...\n";
            return log + base.Handle(request);
        }
    }
}
