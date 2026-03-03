namespace RentACar.Core.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public int BrandId { get; set; } // Sadece 1 tane olmalı!
        public int ColorId { get; set; } // Yeni eklediğimiz renk bağlantısı
        public string Plate { get; set; } = string.Empty;
        public string ModelYear { get; set; } = string.Empty;
        public decimal DailyPrice { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}