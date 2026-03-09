using RentACar.Core.Entities;
using RentACar.DataAccess.Abstract;

namespace RentACar.DataAccess.Concrete.EntityFramework
{
    public class EfBrandDal : EfEntityRepositoryBase<Brand, RentACarContext>, IBrandDal
    {
        public EfBrandDal(RentACarContext context) : base(context)
        {
        }
    }
}