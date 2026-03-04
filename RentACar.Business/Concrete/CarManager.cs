using RentACar.Business.Abstract;
using RentACar.DataAccess.Abstract; 
using RentACar.Core.Entities;
using RentACar.Core.DTOs;
using RentACar.Core.Utilities.Results;

namespace RentACar.Business.Concrete
{
    public class CarManager : ICarService
    {
        private readonly ICarDal _carDal;

        public CarManager(ICarDal carDal)
        {
            _carDal = carDal;
        }

        public IDataResult<List<Car>> GetAll()
        {
            return new SuccessDataResult<List<Car>>(_carDal.GetAllAsync().Result, "Arabalar listelendi.");
        }

        public IDataResult<Car> GetById(int id)
        {
            return new SuccessDataResult<Car>(_carDal.GetByIdAsync(id).Result);
        }

        public IDataResult<List<CarDetailDto>> GetCarDetails()
        {
            // karmaşık LINQ kodları yerine tek satır:
            return new SuccessDataResult<List<CarDetailDto>>(_carDal.GetCarDetails(), "Araba detayları getirildi.");
        }

        public IResult Add(Car car)
        {
            if (car.DailyPrice <= 0) return new ErrorResult("Arabanın günlük fiyatı 0'dan büyük olmalıdır!");

            _carDal.AddAsync(car).Wait();
            return new SuccessResult("Araba sisteme eklendi.");
        }

        public IResult Update(Car car)
        {
            _carDal.Update(car);
            return new SuccessResult("Araba güncellendi.");
        }

        public IResult Delete(Car car)
        {
            var checkCar = _carDal.GetByIdAsync(car.Id).Result;
            if (checkCar == null) return new ErrorResult("Böyle bir araba bulunamadı!");

            _carDal.Delete(car);
            return new SuccessResult("Araba sistemden silindi.");
        }
    }
}