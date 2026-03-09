//Plaka boş olamaz", "Tarih geçmiş olamaz" gibi veri giriş kurallarının olduğu sınıftır.

using FluentValidation;
using RentACar.Core.Entities;

namespace RentACar.Business.ValidationRules.FluentValidation
{
    public class RentalValidator : AbstractValidator<Rental>
    {
        public RentalValidator()
        {
            // Kural 1: CarId boş olamaz
            RuleFor(r => r.CarId).NotEmpty().WithMessage("Araba seçimi zorunludur.");

            // Kural 2: CustomerId boş olamaz
            RuleFor(r => r.CustomerId).NotEmpty().WithMessage("Müşteri seçimi zorunludur.");

            // Kural 3: Kiralama tarihi geçmiş bir tarih olamaz (Opsiyonel)
            RuleFor(r => r.RentDate).GreaterThanOrEqualTo(DateTime.Now.Date)
                .WithMessage("Kiralama tarihi bugünden eski olamaz.");
        }
    }
} 