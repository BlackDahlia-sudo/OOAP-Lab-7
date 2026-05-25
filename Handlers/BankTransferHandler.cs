namespace MoneyTransfer.Handlers
{
    public class BankTransferHandler : BaseTransferHandler
    {
        public override string Handle(TransferRequest request)
        {
            return $"[Банківський переказ] переказано {request.Amount}₴ отримувачу \"{request.Recipient}\".";
        }
    }
}
