using MediatR;
using Ecclesia.Application.Doacoes.Shared; 
namespace Ecclesia.Application.Doacoes.Queries.GetByPeriodo
{
    public record GetDoacoesByPeriodoQuery(DateTime Inicio, DateTime Fim) : IRequest<List<DoacoesResponse>>;
}