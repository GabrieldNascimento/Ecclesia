using MediatR;
using AutoMapper;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Application.Common.Exceptions;

namespace Ecclesia.Application.Eventos.Commands.DeleteEvento
{
    public class DeleteEventoHandler: IRequestHandler<DeleteEventoCommand, EventoResponse>
    {

        private readonly IEventoRepository _eventoRepository;
        private readonly DeleteEventoValidator _validator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteEventoHandler(IEventoRepository eventoRepository, DeleteEventoValidator validator, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _eventoRepository = eventoRepository;
            _validator = validator;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<EventoResponse> Handle(DeleteEventoCommand request, CancellationToken cancellationToken)
        {
            if (!_validator.Validate(request).IsValid)
                throw new BusinessException("Dados inválidos para exclusão do evento");
        
            var eventoExistente = await _eventoRepository.GetByIdAsync(request.Id)
                ?? throw new NotFoundException("Evento não encontrado");
        
            _eventoRepository.Remove(eventoExistente.Id);
        
            await _unitOfWork.SaveChangesAsync();
        
            return _mapper.Map<EventoResponse>(eventoExistente);
        }
    }
}