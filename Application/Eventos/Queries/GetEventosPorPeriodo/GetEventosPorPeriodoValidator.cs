using FluentValidation;
namespace Ecclesia.Application.Eventos.Queries.GetEventosPorPeriodo
{
    public sealed class GetEventosPorPeriodoValidator : AbstractValidator<GetEventosPorPeriodoQuery>
    {
        public GetEventosPorPeriodoValidator()
        {
            RuleFor(x => x.DataInicio)
                .LessThanOrEqualTo(x => x.DataFim)
                .WithMessage("A data de início deve ser menor ou igual à data de fim.");
            
            RuleFor(x => x.DataInicio).Must(x => x != default).WithMessage("A data de início é obrigatória.");

            RuleFor(x => x.DataFim).Must(x => x != default).WithMessage("A data de fim é obrigatória.");
        }
    }
}