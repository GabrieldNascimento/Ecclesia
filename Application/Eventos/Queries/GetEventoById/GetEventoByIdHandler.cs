using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
namespace Ecclesia.Application.Eventos.Queries.GetEventoById{
    public class GetEventoByIdHandler : IRequestHandler<GetEventoByIdQuery, EventoResponse>
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly GetEventoByIdValidator _validator;
        private readonly IMapper _mapper;


        public GetEventoByIdHandler(IEventoRepository repository, GetEventoByIdValidator validator, IMapper mapper)
        {
            _eventoRepository = repository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<EventoResponse> Handle(GetEventoByIdQuery request, CancellationToken cancellationToken)
        {
            if(!_validator.Validate(request).IsValid)
            {
                throw new Exception("Validation failed for GetEventoByIdQuery");
            }

            var evento = await _eventoRepository.GetByIdAsync(request.Id)
             ?? throw new Exception($"Evento with ID {request.Id} not found.");

            return _mapper.Map<EventoResponse>(evento);
        }
    }
}