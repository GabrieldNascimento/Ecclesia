using FluentValidation;
namespace Ecclesia.Application.Eventos.Commands.DeleteEvento
{
    public sealed class DeleteEventoValidator : AbstractValidator<DeleteEventoCommand>
    {
        public DeleteEventoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("O Id do evento é obrigatório.")
                .Must(id => Guid.TryParse(id.ToString(), out _))
                .WithMessage("O ID do evento deve ser um GUID válido.");
;
        }
    }
}