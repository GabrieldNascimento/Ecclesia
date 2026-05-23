using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Application.Common.Exceptions;

namespace Ecclesia.Application.Eventos.Queries.GetEventosPorPeriodo
{
    public class GetEventosPorPeriodoHandler : IRequestHandler<GetEventosPorPeriodoQuery, List<EventoResponse>>
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly GetEventosPorPeriodoValidator _validator;
        private readonly IMapper _mapper;
        public GetEventosPorPeriodoHandler(IEventoRepository eventoRepository, GetEventosPorPeriodoValidator validator, IMapper mapper)
        {
            _eventoRepository = eventoRepository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<List<EventoResponse>> Handle(GetEventosPorPeriodoQuery request, CancellationToken cancellationToken)
        {
            if (!_validator.Validate(request).IsValid)
                throw new BusinessException("Dados inválidos para busca de eventos por período");

            var eventos = await _eventoRepository.GetEventosPorPeriodoAsync(
                request.DataInicio,
                request.DataFim);

            return _mapper.Map<List<EventoResponse>>(eventos);
        }
    }
}