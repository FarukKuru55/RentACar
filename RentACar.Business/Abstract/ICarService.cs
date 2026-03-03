using RentACar.Core.Entities;
using RentACar.Core.DTOs;

namespace RentACar.Business.Abstract
{
    public interface ICarService
    {
        List<Car> GetAll(); 
        void Add(Car car);
        void Update(Car car); // Fiyatı veya plakası değişirse diye
        void Delete(Car car); // Araç sistemden çıkarılırsa diye
        Car GetById(int id);  // Tek bir arabayı bulmak için (Silme ve Güncelleme öncesi lazım)
        List<CarDetailDto> GetCarDetails();

    }
}