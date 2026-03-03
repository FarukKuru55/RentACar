namespace RentACar.Core.Utilities.Results
{
    public class ErrorResult : IResult
    {
        public bool Success => false;
        public string Message { get; }
        public ErrorResult(string message) => Message = message;
        public ErrorResult() => Message = "İşlem başarısız.";
    }
}