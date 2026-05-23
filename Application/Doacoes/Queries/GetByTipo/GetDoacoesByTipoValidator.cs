using FluentValidation;
namespace Ecclesia.Application.Doacoes.Queries.GetByTipo{
    public class GetDoacoesByTipoValidator : AbstractValidator<GetDoacoesByTipoQuery>
    {
        public GetDoacoesByTipoValidator()
        {
            RuleFor(x => x.Tipo).NotEmpty().WithMessage("O tipo de doação é obrigatório.");
            
            RuleFor(x => x.Tipo).MaximumLength(100).WithMessage("O tipo de doação não pode exceder 100 caracteres.");
        }
    }
}