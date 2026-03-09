using RentACar.Business.Abstract;
using RentACar.DataAccess.Abstract;
using RentACar.Core.Entities;
using RentACar.Core.DTOs;
using RentACar.Core.Utilities.Results;
using AutoMapper;

namespace RentACar.Business.Concrete
{
    public class RentalManager : IRentalService
    {
        private readonly IRentalDal _rentalDal;
        private readonly IMapper _mapper;

        public RentalManager(IRentalDal rentalDal, IMapper mapper)
        {
            _rentalDal = rentalDal;
            _mapper = mapper;
        }

        public IDataResult<List<Rental>> GetAll()
        {
            var result = _rentalDal.GetAllAsync().GetAwaiter().GetResult();
            return new SuccessDataResult<List<Rental>>(result, "Kiralamalar listelendi.");
        }

        public IResult Add(Rental rental)
        {
            var rentals = _rentalDal.GetAllAsync().GetAwaiter().GetResult();
            var isCarBusy = rentals.Any(r => r.CarId == rental.CarId && r.ReturnDate == null);

            if (isCarBusy)
            {
                return new ErrorResult("Bu araç henüz teslim edilmediği için tekrar kiralanamaz!");
            }

            rental.RentDate = DateTime.Now;
            _rentalDal.AddAsync(rental).GetAwaiter().GetResult(); // Generic Add metodu

            return new SuccessResult("Kiralama işlemi başarıyla tamamlandı.");
        }

        public IDataResult<List<RentalDetailDto>> GetRentalDetails()
        {
            return new SuccessDataResult<List<RentalDetailDto>>(_rentalDal.GetRentalDetails(), "Kiralama detayları listelendi.");
        }

        public IResult Update(Rental rental)
        {
            _rentalDal.Update(rental); // Generic Update metodu
            return new SuccessResult("Kiralama güncellendi.");
        }

        public IResult UpdateReturnDate(int rentalId)
        {
            var rental = _rentalDal.GetByIdAsync(rentalId).GetAwaiter().GetResult();
            if (rental != null)
            {
                rental.ReturnDate = DateTime.Now;
                _rentalDal.Update(rental);
                return new SuccessResult("Araç teslim alındı.");
            }
            return new ErrorResult("Kiralama kaydı bulunamadı.");
        }

        public IResult Delete(Rental rental)
        {
            _rentalDal.Delete(rental); // Generic Delete metodu
            return new SuccessResult("Kiralama kaydı silindi.");
        }
    }
}