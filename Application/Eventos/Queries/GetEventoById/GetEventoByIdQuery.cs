using Ecclesia.Application.Eventos.Shared;
using MediatR;
namespace Ecclesia.Application.Eventos.Queries.GetEventoById
{
    public record GetEventoByIdQuery(Guid Id) : IRequest<EventoResponse>;
}