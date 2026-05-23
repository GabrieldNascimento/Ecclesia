using Ecclesia.Application.Doacoes.Shared; 
using FluentValidation;
namespace Ecclesia.Application.Doacoes.Queries.GetByPeriodo
{
    public class GetDoacoesByPeriodoValidator : AbstractValidator<GetDoacoesByPeriodoQuery>
    {
        public GetDoacoesByPeriodoValidator()
        {
            RuleFor(x => x.Inicio)
                .LessThan(x => x.Fim)
                .WithMessage("A data de início deve ser anterior à data de fim.");
        }
    }
}