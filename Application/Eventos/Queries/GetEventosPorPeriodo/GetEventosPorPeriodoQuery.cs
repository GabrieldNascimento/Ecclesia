using Ecclesia.Application.Eventos.Shared;
using MediatR;

namespace Ecclesia.Application.Eventos.Queries.GetEventosPorPeriodo
{
    public record GetEventosPorPeriodoQuery(DateTime DataInicio, DateTime DataFim) : IRequest<List<EventoResponse>>;
}