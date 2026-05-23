using Ecclesia.Application.Eventos.Shared;
using MediatR;

namespace Ecclesia.Application.Eventos.Commands.DeleteEvento
{
    public record DeleteEventoCommand(Guid Id) : IRequest<EventoResponse>;
}