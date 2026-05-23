using Ecclesia.Application.Doacoes.Shared;
using MediatR;
using AutoMapper;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Application.Common.Exceptions;
namespace Ecclesia.Application.Doacoes.Queries.GetByPeriodo
{
    public class GetDoacoesByPeriodoHandler : IRequestHandler<GetDoacoesByPeriodoQuery, List<DoacoesResponse>>
    {
         private readonly IDoacoesRepository _eventoRepository;
        private readonly GetDoacoesByPeriodoValidator _validator;
        private readonly IMapper _mapper;

        public GetDoacoesByPeriodoHandler(IDoacoesRepository doacoesRepository, GetDoacoesByPeriodoValidator validator, IMapper mapper)
        {
            _eventoRepository = doacoesRepository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<List<DoacoesResponse>> Handle(GetDoacoesByPeriodoQuery request, CancellationToken cancellationToken)
        {
            var validationResult = _validator.Validate(request);
        
            if (!validationResult.IsValid)
                throw new BusinessException("Dados inválidos para busca por período");
        
            var doacoes = await _eventoRepository.GetByPeriodoAsync(request.Inicio, request.Fim);
        
            if (doacoes is null || !doacoes.Any())
                throw new NotFoundException("Nenhuma doação encontrada no período informado");
        
            return doacoes.Select(d => _mapper.Map<DoacoesResponse>(d)).ToList();
        }
    }
}