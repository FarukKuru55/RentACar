namespace RentACar.Core.DTOs
{
    public class RentalDetailDto
    {
        public int Id { get; set; }
        public string CarPlate { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}