using RentACar.Core.Entities;
using RentACar.Core.Utilities.Results;

namespace RentACar.Business.Abstract
{
    public interface IColorService
    {
        IDataResult<List<Color>> GetAll();
        IDataResult<Color> GetById(int id);

        IResult Add(Color color);
        IResult Update(Color color);
        IResult Delete(Color color);
    }
}