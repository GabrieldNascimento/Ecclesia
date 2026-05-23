using Ecclesia.Application.Doacoes.Shared;
using MediatR;
namespace Ecclesia.Application.Doacoes.Queries.GetDoacoesById
{
    public record GetDoacoesByIdQuery(Guid Id) : IRequest<DoacoesResponse>;
}