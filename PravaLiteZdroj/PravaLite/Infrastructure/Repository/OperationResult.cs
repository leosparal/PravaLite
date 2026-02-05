namespace PravaLite.Infrastructure.Repository
{

    public class OperationResult
    {
        public bool Success { get; private set; }
        public string? Message { get; private set; }

        public OperationResult(bool success, string? message)
        {
            Success = success;
            Message = message;
        }
    }

    public class OperationResultData<T> : OperationResult
    {
        public T? Data { get; set; }

        public OperationResultData(bool success, string? message, T? data)
            : base(success, message)
        {
            Data = data;
        }
    }
}
