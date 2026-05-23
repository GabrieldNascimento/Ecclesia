using MediatR;
using Ecclesia.Application.Eventos.Shared;
namespace Ecclesia.Application.Eventos.Queries.Pesquisar
{
    public record PesquisarQuery(string Termo) : IRequest<List<EventoResponse>>;
}