using RentACar.Core.Entities;

namespace RentACar.Business.Abstract
{
    public interface IColorService
    {
        List<Color> GetAll();
        Color GetById(int id);
        void Add(Color color);
        void Update(Color  color);
        void Delete(Color color );

    }
}