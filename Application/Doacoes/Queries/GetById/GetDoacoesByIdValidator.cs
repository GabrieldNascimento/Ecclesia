using FluentValidation;
namespace Ecclesia.Application.Doacoes.Queries.GetDoacoesById
{
    public sealed class GetDoacoesByIdValidator : AbstractValidator<GetDoacoesByIdQuery>
    {
        public GetDoacoesByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID da doação é obrigatório.")
                .Must(id => Guid.TryParse(id.ToString(), out _)).WithMessage("O ID da doação deve ser um GUID válido.");
        }
    }
} 