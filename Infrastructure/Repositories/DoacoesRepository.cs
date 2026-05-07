using Ecclesia.Context;
using Ecclesia.Models;
using Ecclesia.Repositories;
using Ecclesia.Repositories.Interfaces;

namespace Ecclesia.Infrastructure.Repositories
{
    public class DoacoesRepository : Repository<Doacoes>, IDoacoesRepository
    {
        public DoacoesRepository(AppDbContext context): base(context)  
        {
        }
        
        public Task<IEnumerable<Doacoes>> GetByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Doacoes>> GetByTipoAsync(string tipo)
        {
            throw new NotImplementedException();
        }

        public Task<decimal> GetTotalArrecadadoAsync()
        {
            throw new NotImplementedException();
        }
    }
}