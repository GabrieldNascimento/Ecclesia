using AutoMapper;
using Ecclesia.API.DTOs;
using Ecclesia.Application.Doacoes.Commands.CreateDoacao;
using Ecclesia.Application.Doacoes.Shared;
using Ecclesia.Models;

namespace Ecclesia.API.Mappings;

public class DoacaoProfile : Profile
{
    public DoacaoProfile()
    {
        // DTO -> Command
        CreateMap<DoacoesDTO, CreateDoacaoCommand>();

        // Command -> Entity
        CreateMap<CreateDoacaoCommand, Doacao>()
        .ConstructUsing(src =>
            new Doacao(
                src.Nome,
                src.Valor,
                src.Tipo
            )
        );

        // Entity -> Response
        CreateMap<Doacao, DoacoesResponse>();
    }
}