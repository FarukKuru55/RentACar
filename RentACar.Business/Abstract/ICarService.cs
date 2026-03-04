using RentACar.Core.Entities;
using RentACar.Core.DTOs;
using RentACar.Core.Utilities.Results; // Result mimarisini buraya dahil ettik

namespace RentACar.Business.Abstract
{
    public interface ICarService
    {
        IDataResult<List<Car>> GetAll();
        IDataResult<Car> GetById(int id);  // Tek bir arabayı bulmak için
        IDataResult<List<CarDetailDto>> GetCarDetails(); // Özel DTO metodumuz

        IResult Add(Car car);    // void yerine IResult
        IResult Update(Car car); // Fiyatı veya plakası değişirse
        IResult Delete(Car car); // Araç sistemden çıkarılırsa
    }
}