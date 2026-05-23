using Ecclesia.Commom;
using Ecclesia.Context;
using Ecclesia.Models.Entities;
using Ecclesia.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecclesia.Repositories
{
    public class Repository<T> : IRepository<T> where T : Entity
    {
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(T entity)
        {
            Guard.AgainstNull(entity); 
            _context.Set<T>().Add(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Set<T>().AnyAsync(x => x.Id == id);   
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(x => x.Id == id);
        }
        

        public void Remove(Guid id)
        {   
            var entity = _context.Set<T>().FirstOrDefault(x => x.Id == id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
            }   
        }
    }
}