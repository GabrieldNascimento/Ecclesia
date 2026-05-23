using MediatR;
using AutoMapper;
using Ecclesia.Application.Doacoes.Shared;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Models;
using FluentValidation;
using Ecclesia.Application.Common.Exceptions;
namespace Ecclesia.Application.Doacoes.Commands.CreateDoacao
{
    public class CreateDoacaoHandler : IRequestHandler<CreateDoacaoCommand, DoacoesResponse>
    {

        private readonly IDoacoesRepository _doacaoRepository;
        private readonly IValidator<CreateDoacaoCommand> _validator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateDoacaoHandler(IDoacoesRepository doacaoRepository, IValidator<CreateDoacaoCommand> validator, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _doacaoRepository = doacaoRepository;
            _validator = validator;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<DoacoesResponse> Handle(CreateDoacaoCommand request, CancellationToken cancellationToken)
        {
            var validationResult = _validator.Validate(request);
        
            if (!validationResult.IsValid)
                throw new BusinessException("Dados inválidos para criação da doação");
        
            var doacaoExistente = await _doacaoRepository.GetDoacaoPorNomeAsync(request.Nome);
        
            if (doacaoExistente is not null)
                throw new BusinessException("Já existe uma doação com esse nome");
        
            var doacao = _mapper.Map<Doacao>(request);
        
            _doacaoRepository.Add(doacao);
        
            await _unitOfWork.SaveChangesAsync();
        
            return _mapper.Map<DoacoesResponse>(doacao);
        }
    }
}