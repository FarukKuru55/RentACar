using RentACar.Business.Abstract;
using RentACar.DataAccess.Concrete;
using RentACar.Core.Entities;
using RentACar.Core.DTOs;
using RentACar.Core.Utilities.Results;

namespace RentACar.Business.Concrete
{
    public class RentalManager : IRentalService
    {
        private readonly RentACarContext _context;

        public RentalManager(RentACarContext context)
        {
            _context = context;
        }

        public IDataResult<List<Rental>> GetAll()
        {
            return new SuccessDataResult<List<Rental>>(_context.Rentals.ToList(), "Kiralamalar listelendi.");
        }

        public IResult Add(Rental rental)
        {
            var isCarBusy = _context.Rentals.Any(r => r.CarId == rental.CarId && r.ReturnDate == null);

            if (isCarBusy)
            {
                return new ErrorResult("Bu araç henüz teslim edilmediği için tekrar kiralanamaz!");
            }

            rental.RentDate = DateTime.Now;
            _context.Rentals.Add(rental);
            _context.SaveChanges();

            return new SuccessResult("Kiralama işlemi başarıyla tamamlandı.");
        }

        public IDataResult<List<RentalDetailDto>> GetRentalDetails()
        {
            var result = from r in _context.Rentals
                         join c in _context.Cars on r.CarId equals c.Id
                         join cust in _context.Customers on r.CustomerId equals cust.Id
                         select new RentalDetailDto
                         {
                             Id = r.Id,
                             CarPlate = c.Plate,
                             CustomerName = cust.FirstName + " " + cust.LastName,
                             RentDate = r.RentDate,
                             ReturnDate = r.ReturnDate
                         };
            return new SuccessDataResult<List<RentalDetailDto>>(result.ToList(), "Kiralama detayları listelendi.");
        }

        public IResult Update(Rental rental)
        {
            _context.Rentals.Update(rental);
            _context.SaveChanges();
            return new SuccessResult("Kiralama güncellendi.");
        }

        public IResult UpdateReturnDate(int rentalId)
        {
            var rental = _context.Rentals.FirstOrDefault(r => r.Id == rentalId);
            if (rental != null)
            {
                rental.ReturnDate = DateTime.Now;
                _context.SaveChanges();
                return new SuccessResult("Araç teslim alındı.");
            }
            return new ErrorResult("Kiralama kaydı bulunamadı.");
        }

        public IResult Delete(Rental rental)
        {
            _context.Rentals.Remove(rental);
            _context.SaveChanges();
            return new SuccessResult("Kiralama kaydı silindi.");
        }
    }
}