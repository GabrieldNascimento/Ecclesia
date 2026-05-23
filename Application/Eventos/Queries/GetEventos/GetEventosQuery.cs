using MediatR;
using Ecclesia.Application.Eventos.Shared;
namespace Ecclesia.Application.Eventos.Queries.GetEventos
{
    public record GetEventosQuery() : IRequest<List<EventoResponse>>;
}