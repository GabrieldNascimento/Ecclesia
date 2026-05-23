using MediatR;
using Ecclesia.Application.Doacoes.Shared; 
namespace Ecclesia.Application.Doacoes.Queries.GetByTipo
{
    public record GetDoacoesByTipoQuery(string Tipo) : IRequest<List<DoacoesResponse>>;
}