using RentACar.Core.Entities;
using RentACar.DataAccess.Abstract;

namespace RentACar.DataAccess.Concrete.EntityFramework
{
    public class EfColorDal : EfEntityRepositoryBase<Color, RentACarContext>, IColorDal
    {
        public EfColorDal(RentACarContext context) : base(context)
        {
        }
    }
}