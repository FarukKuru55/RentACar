using RentACar.Core.Entities;
using RentACar.DataAccess.Abstract;
using RentACar.Core.DTOs;
using System.Linq; // Join işlemleri için şart

namespace RentACar.DataAccess.Concrete.EntityFramework
{
    public class EfCarDal : EfEntityRepositoryBase<Car, RentACarContext>, ICarDal
    {
        public List<CarDetailDto> GetCarDetails()
        {
            // Yeni bir bağlantı (context) açıyoruz, işimiz bitince kapanacak
            using (RentACarContext context = new RentACarContext())
            {
                var result = from c in context.Cars
                             join b in context.Brands on c.BrandId equals b.Id
                             join cl in context.Colors on c.ColorId equals cl.Id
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
}