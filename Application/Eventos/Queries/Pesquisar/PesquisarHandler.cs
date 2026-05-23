using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Models;
namespace Ecclesia.Application.Eventos.Queries.Pesquisar
    {
    public class PesquisarHandler : IRequestHandler<PesquisarQuery, List<EventoResponse>>
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly PesquisarValidator _validator;
        private readonly IMapper _mapper;

        public PesquisarHandler(IEventoRepository eventoRepository, PesquisarValidator validator, IMapper mapper)
        {
            _eventoRepository = eventoRepository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<List<EventoResponse>> Handle(PesquisarQuery request, CancellationToken cancellationToken)
        {
            if(!_validator.Validate(request).IsValid)
            {
                throw new Exception("Criar uma exceção para isso");
            }

            var eventos = await _eventoRepository.PesquisarAsync(request.Termo) ?? throw new Exception("Criar uma exceção para isso");

            return _mapper.Map<List<EventoResponse>>(eventos);
        }

    }
}