using RentACar.Core.DataAccess.Abstract;
using RentACar.Core.Entities;
using RentACar.Core.DTOs;


namespace RentACar.DataAccess.Abstract
{
    public interface ICarDal : IEntityRepository<Car>
    {
        List<CarDetailDto> GetCarDetails();
    }
}