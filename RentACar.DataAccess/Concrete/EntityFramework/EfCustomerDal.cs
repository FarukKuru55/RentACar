using RentACar.Core.Entities;
using RentACar.DataAccess.Abstract;

namespace RentACar.DataAccess.Concrete.EntityFramework
{
    public class EfCustomerDal : EfEntityRepositoryBase<Customer, RentACarContext>, ICustomerDal
    {
        public EfCustomerDal(RentACarContext context) : base(context)
        {
        }
    }
}