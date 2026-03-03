using RentACar.Business.Abstract;
using RentACar.DataAccess.Concrete;
using RentACar.Core.Entities;

namespace RentACar.Business.Concrete
{
    public class BrandManager : IBrandService
    {
        private readonly RentACarContext _context;
        public BrandManager(RentACarContext context) => _context = context;

        public List<Brand> GetAll() => _context.Brands.ToList();
        public void Add(Brand brand) { _context.Brands.Add(brand); _context.SaveChanges(); }

        public Brand GetById(int id)
        {
            return _context.Brands.FirstOrDefault(b => b.Id == id);
        }

        public void Update(Brand brand)
        {
            _context.Brands.Update(brand);
            _context.SaveChanges();
        }

        public void Delete(Brand brand)
        {
            _context.Brands.Remove(brand);
            _context.SaveChanges();
        }
    }
}