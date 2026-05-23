namespace Ecclesia.Application.Doacoes.Shared
{
    public record DoacoesResponse(Guid Id, string Nome, decimal Valor, DateTime Data, string Tipo, StatusDoacao status);
}
