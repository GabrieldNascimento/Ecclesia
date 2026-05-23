using Ecclesia.Application.Doacoes.Shared;
using MediatR;
using AutoMapper;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Application.Common.Exceptions;
namespace Ecclesia.Application.Doacoes.Queries.GetByTipo
{
    public class GetDoacoesByTipoHandler : IRequestHandler<GetDoacoesByTipoQuery, List<DoacoesResponse>>
    {
        private readonly IDoacoesRepository _doacaoRepository;
        private readonly IMapper _mapper;

        private readonly GetDoacoesByTipoValidator _validator;

        public GetDoacoesByTipoHandler(IDoacoesRepository doacaoRepository, IMapper mapper, GetDoacoesByTipoValidator validator)
        {
            _doacaoRepository = doacaoRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<List<DoacoesResponse>> Handle(GetDoacoesByTipoQuery request, CancellationToken cancellationToken)
        {
            var validationResult = _validator.Validate(request);
        
            if (!validationResult.IsValid)
                throw new BusinessException("Dados inválidos para busca por tipo");
        
            var doacoes = await _doacaoRepository.GetByTipoAsync(request.Tipo);
        
            if (doacoes is null || !doacoes.Any())
                throw new NotFoundException("Nenhuma doação encontrada para esse tipo");
        
            return _mapper.Map<List<DoacoesResponse>>(doacoes);
        }
    }
}