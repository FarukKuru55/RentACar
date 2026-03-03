namespace RentACar.Core.Utilities.Results
{
    public class SuccessDataResult<T> : SuccessResult, IDataResult<T>
    {
        public T Data { get; }
        public SuccessDataResult(T data, string message) : base(message) => Data = data;
        public SuccessDataResult(T data) : base() => Data = data;
    }
}