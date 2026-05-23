using MediatR;
using AutoMapper;
using Ecclesia.Application.Doacoes.Shared;
using Ecclesia.Repositories.Interfaces;
namespace Ecclesia.Application.Doacoes.Queries.GetDoacoesById{
    public class GetDoacoesByIdHandler : IRequestHandler<GetDoacoesByIdQuery, DoacoesResponse>
    {
        private readonly IDoacoesRepository _doacaoRepository;
        private readonly GetDoacoesByIdValidator _validator;
        private readonly IMapper _mapper;


        public GetDoacoesByIdHandler(IDoacoesRepository repository, GetDoacoesByIdValidator validator, IMapper mapper)
        {
            _doacaoRepository = repository;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<DoacoesResponse> Handle(GetDoacoesByIdQuery request, CancellationToken cancellationToken)
        {
            if(!_validator.Validate(request).IsValid)
            {
                throw new Exception("Validation failed for GetDoacoesByIdQuery");
            }

            var doacao = await _doacaoRepository.GetByIdAsync(request.Id)
             ?? throw new Exception($"Doação with ID {request.Id} not found.");

            return _mapper.Map<DoacoesResponse>(doacao);
        }
    }
}