using RentACar.Business.Abstract;
using RentACar.DataAccess.Concrete;
using RentACar.Core.Entities;
using RentACar.Core.DTOs;

namespace RentACar.Business.Concrete
{
    public class CarManager : ICarService
    {
        private readonly RentACarContext _context;

        public CarManager(RentACarContext context)
        {
            _context = context;
        }

        public List<Car> GetAll()
        {
            return _context.Cars.ToList();
        }

        public void Add(Car car)
        {
            _context.Cars.Add(car);
            _context.SaveChanges();
        }


        public void Update(Car car)
        {
            _context.Cars.Update(car);
            _context.SaveChanges();
        }

        public void Delete(Car car)
        {
            _context.Cars.Remove(car);
            _context.SaveChanges();
        }

        public Car GetById(int id)
        {
            return _context.Cars.FirstOrDefault(c => c.Id == id);
        }
        public List<CarDetailDto> GetCarDetails()
        {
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