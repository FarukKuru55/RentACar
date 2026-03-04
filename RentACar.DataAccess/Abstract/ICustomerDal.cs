using RentACar.Core.DataAccess.Abstract;
using RentACar.Core.Entities;

namespace RentACar.DataAccess.Abstract
{
     
    public interface ICustomerDal : IEntityRepository<Customer>
    {
    }
}
