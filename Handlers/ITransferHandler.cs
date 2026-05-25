namespace MoneyTransfer.Handlers
{
    public interface ITransferHandler
    {
        ITransferHandler SetNext(ITransferHandler next);

        string Handle(TransferRequest request);
    }
}
