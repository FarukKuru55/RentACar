using RentACar.Business.Abstract;
using RentACar.DataAccess.Concrete;
using RentACar.Core.Entities;

namespace RentACar.Business.Concrete
{
    public class ColorManager : IColorService
    {
        private readonly RentACarContext _context;

        public ColorManager(RentACarContext context)
        {
            _context = context;
        }

        public List<Color> GetAll()
        {
            return _context.Colors.ToList();
        }

        public Color GetById(int id)
        {
            return _context.Colors.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Color color)
        {
            _context.Colors.Add(color);
            _context.SaveChanges();
        }

        public void Update(Color color)
        {
            _context.Colors.Update(color);
            _context.SaveChanges();
        }

        public void Delete(Color color)
        {
            _context.Colors.Remove(color);
            _context.SaveChanges();
        }
    }
}