using Ecclesia.Application.Eventos.Shared;
using MediatR;

namespace Ecclesia.Application.Eventos.Commands.CreateEvento
{
    public record CreateEventoCommand(string Titulo, string Descricao, DateTime Data) : IRequest<EventoResponse>;
}