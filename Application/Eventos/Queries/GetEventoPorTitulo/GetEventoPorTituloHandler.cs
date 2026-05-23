using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Application.Common.Exceptions;

namespace Ecclesia.Application.Eventos.Queries.GetEventoPorTitulo
{
    public class GetEventoPorTituloHandler : IRequestHandler<GetEventoPorTituloQuery, EventoResponse>
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly GetEventoPorTituloValidator _validator;
        private readonly IMapper _mapper;

        public GetEventoPorTituloHandler(IEventoRepository eventoRepository, GetEventoPorTituloValidator validator, IMapper mapper)
        {
            _eventoRepository = eventoRepository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<EventoResponse> Handle(GetEventoPorTituloQuery request, CancellationToken cancellationToken)
        {
            if (!_validator.Validate(request).IsValid)
                throw new BusinessException("Dados inválidos para busca do evento por título");

            var evento = await _eventoRepository.GetEventoPorTituloAsync(request.Titulo)
                ?? throw new NotFoundException("Evento não encontrado");

            return _mapper.Map<EventoResponse>(evento);
        }
    }
}