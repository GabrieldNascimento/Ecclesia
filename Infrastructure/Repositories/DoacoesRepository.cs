using Ecclesia.Context;
using Ecclesia.Models;
using Ecclesia.Repositories;
using Ecclesia.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecclesia.Infrastructure.Repositories
{
    public class DoacoesRepository : Repository<Doacao>, IDoacoesRepository
    {
        public DoacoesRepository(AppDbContext context): base(context)  
        {
        }
        
        public async Task<IEnumerable<Doacao>> GetByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Doacoes
                .AsNoTracking()
                .Where(d => d.Data >= inicio && d.Data <= fim)
                .ToListAsync();
        }

        public async Task<Doacao?> GetDoacaoPorNomeAsync(string nome)
        {
            return await _context.Doacoes.FirstOrDefaultAsync(d => d.Nome == nome);
        }

        public async Task<IEnumerable<Doacao>> GetByTipoAsync(string tipo)
        {
            return await _context.Doacoes
                .AsNoTracking()
                .Where(d => d.Tipo == tipo)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalArrecadadoAsync()
        {
            return await _context.Doacoes
                .AsNoTracking()
                .SumAsync(d => d.Valor);
        }
    }
}