namespace MoneyTransfer.Handlers
{
    public abstract class BaseTransferHandler : ITransferHandler
    {
        private ITransferHandler? _next;

        public ITransferHandler SetNext(ITransferHandler next)
        {
            _next = next;
            return next;
        }

        public virtual string Handle(TransferRequest request)
        {
            if (_next != null)
                return _next.Handle(request);

            return $"Жоден спосіб переказу не підійшов для суми {request.Amount}₴.";
        }
    }
}
