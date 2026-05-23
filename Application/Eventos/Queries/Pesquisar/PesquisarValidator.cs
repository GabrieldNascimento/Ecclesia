using FluentValidation;
namespace Ecclesia.Application.Eventos.Queries.Pesquisar
{
    public sealed class PesquisarValidator : AbstractValidator<PesquisarQuery>
    {
        public PesquisarValidator()
        {
            RuleFor(x => x.Termo)
                .NotEmpty().WithMessage("O termo de pesquisa é obrigatório.")
                .MaximumLength(100).WithMessage("O termo de pesquisa deve ter no máximo 100 caracteres.");
        }
    }
}