using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Models;
using Ecclesia.Application.Common.Exceptions;
namespace Ecclesia.Application.Eventos.Commands.CreateEvento
{
    public class CreateEventoHandler : IRequestHandler<CreateEventoCommand, EventoResponse>
    {

        private readonly IEventoRepository _eventoRepository;
        private readonly CreateEventoValidator _validator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateEventoHandler(IEventoRepository eventoRepository, CreateEventoValidator validator, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _eventoRepository = eventoRepository;
            _validator = validator;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<EventoResponse> Handle(CreateEventoCommand request, CancellationToken cancellationToken)
        {
            //Tenho que validar o command 
            if (!_validator.Validate(request).IsValid)
            {
                throw new BusinessException("Dados inválidos para criação do evento");
            }

            // Verificar se não existe nada na database
            var eventoExistente = await _eventoRepository.GetEventoPorTituloAsync(request.Titulo);
            if (eventoExistente is not null)
            {
                throw new BusinessException("Evento já existe");
            }

            // Criar
            var evento = _mapper.Map<Evento>(request);
            _eventoRepository.Add(evento);

            //Salvar
            await _unitOfWork.SaveChangesAsync();
            // Enviar um Response
            return _mapper.Map<EventoResponse>(evento);
        }
    }
}