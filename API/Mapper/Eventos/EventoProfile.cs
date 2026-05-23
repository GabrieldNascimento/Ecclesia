using AutoMapper;
using Ecclesia.API.DTOs;
using Ecclesia.Application.Eventos.Commands.CreateEvento;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Models;

namespace Ecclesia.API.Mappings;

public class EventoProfile : Profile
{
    public EventoProfile()
    {
        // DTO -> Command
        CreateMap<EventoDTO, CreateEventoCommand>();

        // Command -> Entity
        CreateMap<CreateEventoCommand, Evento>()
            .ConstructUsing(src =>
                new Evento(
                    src.Titulo,
                    src.Descricao,
                    src.Data
                )
            );

        // Entity -> Response
        CreateMap<Evento, EventoResponse>();
    }
}