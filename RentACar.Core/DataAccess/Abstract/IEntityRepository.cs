using RentACar.Core.DataAccess.Abstract; 
using RentACar.Core.Entities;

namespace RentACar.Core.DataAccess.Abstract
{
    // T bir referans tip (class) olmalı ve IEntity'den türemeli 
    public interface IEntityRepository<T> where T : class, new()
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}