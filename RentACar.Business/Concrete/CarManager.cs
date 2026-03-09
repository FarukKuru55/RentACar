using RentACar.Business.Abstract;
using RentACar.DataAccess.Abstract;
using RentACar.Core.Entities;
using RentACar.Core.DTOs;
using RentACar.Core.Utilities.Results;
using AutoMapper;

namespace RentACar.Business.Concrete
{
    public class CarManager : ICarService
    {
        private readonly ICarDal _carDal;
        private readonly IMapper _mapper; 

        public CarManager(ICarDal carDal, IMapper mapper)
        {
            _carDal = carDal;
            _mapper = mapper;
        }

        public IDataResult<List<Car>> GetAll()
        {
            var result = _carDal.GetAllAsync().GetAwaiter().GetResult();
            return new SuccessDataResult<List<Car>>(result, "Arabalar listelendi.");
        }

        public IDataResult<Car> GetById(int id)
        {
            var result = _carDal.GetByIdAsync(id).GetAwaiter().GetResult();
            return new SuccessDataResult<Car>(result);
        }

        public IDataResult<List<CarDetailDto>> GetCarDetails()
        {
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetCarDetails(), "Araba detayları getirildi.");
        }

        public IResult Add(Car car)
        {

            if (car.DailyPrice <= 0) return new ErrorResult("Arabanın günlük fiyatı 0'dan büyük olmalıdır!");

            _carDal.AddAsync(car).GetAwaiter().GetResult();
            return new SuccessResult("Araba sisteme eklendi.");
        }

        public IResult Update(Car car)
        {
            _carDal.Update(car);
            return new SuccessResult("Araba güncellendi.");
        }

        public IResult Delete(Car car)
        {
            var checkCar = _carDal.GetByIdAsync(car.Id).GetAwaiter().GetResult();
            if (checkCar == null) return new ErrorResult("Böyle bir araba bulunamadı!");

            _carDal.Delete(car);
            return new SuccessResult("Araba sistemden silindi.");
        }
    }
}