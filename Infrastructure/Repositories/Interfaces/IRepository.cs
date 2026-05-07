using Ecclesia.Models.Entities;

namespace Ecclesia.Repositories
{
    public interface IRepository<T> where T : Entity    
    {
        Task<T?> GetByIdAsync(Guid id);

        Task<bool> ExistsAsync(Guid id);

        void Add(T entity);

        void Remove(Guid id);   
    }
}