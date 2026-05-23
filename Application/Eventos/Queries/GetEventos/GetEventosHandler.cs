using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Application.Common.Exceptions;

namespace Ecclesia.Application.Eventos.Queries.GetEventos
{
    public class GetEventosHandler : IRequestHandler<GetEventosQuery, List<EventoResponse>>
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly IMapper _mapper;

        public GetEventosHandler(IEventoRepository eventoRepository, IMapper mapper)
        {
            _eventoRepository = eventoRepository;
            _mapper = mapper;
        }

        public async Task<List<EventoResponse>> Handle(GetEventosQuery request, CancellationToken cancellationToken)
        {
            var eventos = await _eventoRepository.GetAllAsync();
            return eventos.Select(_mapper.Map<EventoResponse>).ToList();
        }
    }
}