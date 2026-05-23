using Ecclesia.Application.Doacoes.Shared;
using MediatR;

namespace Ecclesia.Application.Doacoes.Commands.CreateDoacao
{
    public record CreateDoacaoCommand( string Nome, Decimal Valor, string Tipo) 
    : IRequest<DoacoesResponse>;
}