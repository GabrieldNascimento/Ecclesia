using FluentValidation;
namespace Ecclesia.Application.Eventos.Queries.GetEventoPorTitulo
{
    public sealed class GetEventoPorTituloValidator : AbstractValidator<GetEventoPorTituloQuery>
    {
        public GetEventoPorTituloValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("O título do evento é obrigatório.")
                .MaximumLength(200).WithMessage("O título do evento deve ter no máximo 200 caracteres.");
        }
    }
}