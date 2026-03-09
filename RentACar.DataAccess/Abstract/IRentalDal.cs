using RentACar.Core.DataAccess.Abstract;
using RentACar.Core.Entities;
using RentACar.Core.DTOs;

namespace RentACar.DataAccess.Abstract
{
    public interface IRentalDal : IEntityRepository<Rental>
    {
        List<RentalDetailDto> GetRentalDetails();
    }
}