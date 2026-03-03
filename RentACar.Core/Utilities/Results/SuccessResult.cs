namespace RentACar.Core.Utilities.Results
{
    public class SuccessResult : IResult
    {
        public bool Success => true;
        public string Message { get; }
        public SuccessResult(string message) => Message = message;
        public SuccessResult() => Message = "İşlem başarılı.";
    }
}