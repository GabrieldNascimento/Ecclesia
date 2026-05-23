namespace Ecclesia.Application.Eventos.Shared
{
    public record EventoResponse(Guid Id, string Titulo, string Descricao, DateTime Data);
}