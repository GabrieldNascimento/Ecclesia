using Ecclesia.Models;

namespace Ecclesia.Repositories.Interfaces
{
    public interface IEventoRepository : IRepository<Evento>
    {
        Task<IEnumerable<Evento>> GetEventosFuturosAsync();

        Task<IEnumerable<Evento>> PesquisarAsync(string termo);

        Task<Evento> GetEventoPorTituloAsync(string titulo);

        Task<IEnumerable<Evento>> GetEventosPorPeriodoAsync(
    DateTime inicio,
    DateTime fim);
    }
}