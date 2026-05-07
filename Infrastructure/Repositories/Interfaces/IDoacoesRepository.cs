using Ecclesia.Models;

namespace Ecclesia.Repositories.Interfaces
{
    public interface IDoacoesRepository : IRepository<Doacoes>
{
    Task<IEnumerable<Doacoes>> GetByTipoAsync(string tipo);

    Task<IEnumerable<Doacoes>> GetByPeriodoAsync(
        DateTime inicio,
        DateTime fim);

    Task<decimal> GetTotalArrecadadoAsync();
}
}