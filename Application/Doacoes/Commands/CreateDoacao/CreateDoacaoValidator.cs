using FluentValidation;
namespace Ecclesia.Application.Doacoes.Commands.CreateDoacao
{
    public sealed class CreateDoacaoValidator : AbstractValidator<CreateDoacaoCommand>
    {
        public CreateDoacaoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome da doação é obrigatório.")
                .MaximumLength(100).WithMessage("O nome da doação deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Valor)
            .GreaterThan(0)
            .WithMessage("O valor da doação deve ser maior que zero.")
            .PrecisionScale(10, 2, true).WithMessage("O valor da doação deve ter no máximo 10 dígitos e 2 casas decimais.");

            RuleFor(x => x.Tipo).NotEmpty().WithMessage("O tipo de doação é obrigatório.")
                .MaximumLength(100).WithMessage("O tipo de doação deve ter no máximo 100 caracteres.");
        }
    }
}