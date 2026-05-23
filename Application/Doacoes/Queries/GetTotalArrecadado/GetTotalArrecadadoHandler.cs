using MediatR;
using AutoMapper;
using Ecclesia.Repositories.Interfaces;
using Ecclesia.Models;
namespace Ecclesia.Application.Doacoes.Queries.GetTotalArrecadado
{
    public class GetTotalArrecadadoHandler : IRequestHandler<GetTotalArrecadadoQuery, decimal>
    {
        private readonly IDoacoesRepository _doacaoRepository;
        private readonly IMapper _mapper;

        public GetTotalArrecadadoHandler(IDoacoesRepository doacaoRepository, IMapper mapper)
        {
            _doacaoRepository = doacaoRepository;
            _mapper = mapper;
        }

        public async Task<decimal> Handle(GetTotalArrecadadoQuery request, CancellationToken cancellationToken)
        {
            var total = await _doacaoRepository.GetTotalArrecadadoAsync();
        
            return total;
        }
    }
}