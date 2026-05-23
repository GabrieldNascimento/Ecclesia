using Ecclesia.Models;

namespace Ecclesia.Repositories.Interfaces
{
    public interface IDoacoesRepository : IRepository<Doacao>
{
    Task<Doacao?> GetDoacaoPorNomeAsync(string nome);
    Task<IEnumerable<Doacao>> GetByTipoAsync(string tipo);

    Task<IEnumerable<Doacao>> GetByPeriodoAsync(
        DateTime inicio,
        DateTime fim);

    Task<decimal> GetTotalArrecadadoAsync();
}
}