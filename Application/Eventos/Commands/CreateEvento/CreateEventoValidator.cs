using FluentValidation;
using FluentValidation.Results;

namespace Ecclesia.Application.Eventos.Commands.CreateEvento
{
    public class CreateEventoValidator : AbstractValidator<CreateEventoCommand>
    {
        public CreateEventoValidator()
        {
            RuleFor(E => E.Titulo)
                .NotEmpty().WithMessage("Titulo is required.")
                .MaximumLength(100).WithMessage("Titulo cannot exceed 100 characters.");

            RuleFor(E => E.Descricao)
                .NotEmpty().WithMessage("Descricao is required.")
                .MaximumLength(200).WithMessage("Descricao cannot exceed 200 characters.");

            RuleFor(E => E.Data)
                .NotEmpty()
                .GreaterThan(DateTime.Now).WithMessage("Data must be in the future.")
                .WithMessage("Data is required.");
        }
    }
}