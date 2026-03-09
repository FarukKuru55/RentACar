using RentACar.Core.Entities;
using RentACar.DataAccess.Abstract;
using RentACar.Core.DTOs;
using System.Linq;
using System.Collections.Generic;

namespace RentACar.DataAccess.Concrete.EntityFramework
{
    public class EfCarDal : EfEntityRepositoryBase<Car, RentACarContext>, ICarDal
    {
        // Constructor: Context'i base sınıfa fırlatıyoruz
        public EfCarDal(RentACarContext context) : base(context)
        {
        }

        public List<CarDetailDto> GetCarDetails()
        {
            // Artık new'leme yok, miras aldığımız _context'i kullanıyoruz
            var result = from c in _context.Cars
                         join b in _context.Brands on c.BrandId equals b.Id
                         join cl in _context.Colors on c.ColorId equals cl.Id
                         select new CarDetailDto
                         {
                             Id = c.Id,
                             BrandName = b.Name,
                             ColorName = cl.Name,
                             Plate = c.Plate,
                             DailyPrice = c.DailyPrice
                         };
            return result.ToList();
        }
    }
}