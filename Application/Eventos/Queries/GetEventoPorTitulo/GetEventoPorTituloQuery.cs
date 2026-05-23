using MediatR;
using Ecclesia.Application.Eventos.Shared;
namespace Ecclesia.Application.Eventos.Queries.GetEventoPorTitulo
{
    public record GetEventoPorTituloQuery(string Titulo) : IRequest<EventoResponse>;
}