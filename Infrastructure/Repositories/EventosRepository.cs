using Ecclesia.Context;
using Ecclesia.Models;
using Ecclesia.Repositories;
using Ecclesia.Repositories.Interfaces;

namespace Ecclesia.Infrastructure.Repositories
{
    public class EventosRepository : Repository<Evento>, IEventoRepository
    {
        public EventosRepository(AppDbContext context): base(context)  
        {
        }

        public Task<IEnumerable<Evento>> GetEventosFuturosAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Evento>> GetEventosPorPeriodoAsync(DateTime inicio, DateTime fim)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Evento>> PesquisarAsync(string termo)
        {
            throw new NotImplementedException();
        }
    }
}