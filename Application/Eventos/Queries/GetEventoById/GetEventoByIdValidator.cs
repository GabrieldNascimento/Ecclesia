using FluentValidation;
namespace Ecclesia.Application.Eventos.Queries.GetEventoById
{
    public sealed class GetEventoByIdValidator : AbstractValidator<GetEventoByIdQuery>
    {
        public GetEventoByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do evento é obrigatório.")
                .Must(id => Guid.TryParse(id.ToString(), out _)).WithMessage("O ID do evento deve ser um GUID válido.");
        }
    }
} 