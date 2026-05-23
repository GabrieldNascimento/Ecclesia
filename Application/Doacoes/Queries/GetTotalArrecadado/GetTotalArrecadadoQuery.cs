using MediatR;
namespace Ecclesia.Application.Doacoes.Queries.GetTotalArrecadado
{
    public record GetTotalArrecadadoQuery() : IRequest<decimal>;
}