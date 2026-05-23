using Ecclesia.Context;
using Ecclesia.Models;
using Ecclesia.Repositories;
using Ecclesia.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecclesia.Infrastructure.Repositories
{
    public class EventosRepository : Repository<Evento>, IEventoRepository
    {
        public EventosRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Evento?> GetEventoPorTituloAsync(string titulo)
        {
            return await _context.Eventos.FirstOrDefaultAsync(e => e.Titulo == titulo);
        }

        public async Task<IEnumerable<Evento>> GetEventosFuturosAsync()
        {
            return await _context.Eventos
                .AsNoTracking()
                .Where(e => e.Data > DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<IEnumerable<Evento>> GetEventosPorPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Eventos
                .AsNoTracking()
                .Where(e => e.Data >= inicio && e.Data <= fim)
                .ToListAsync();
        }

        public async Task<IEnumerable<Evento>> PesquisarAsync(string termo)
        {
            return await _context.Eventos
                .AsNoTracking()
                .Where(e => e.Titulo.Contains(termo) ||
                    (e.Descricao != null && e.Descricao.Contains(termo)))      
                .ToListAsync();
        }   
    }
}
        