using FluentValidation;

namespace Wyrmforge.Core.Validations
{
    public class LiftEntryValidator : AbstractValidator<LiftEntry>
    {
        public LiftEntryValidator() {
            RuleFor(l => l.Weight).GreaterThan(0m).WithMessage("Input must equal to 1 or more. ");
            RuleFor(l => l.Reps).GreaterThanOrEqualTo(1).WithMessage("Input must be equal to 1 or more.");

            // 1m / 20m represents a decimal number
            RuleFor(l => l.RPE)
                .InclusiveBetween(1m, 20m)
                .When(l => l.RPE.HasValue)
                .WithMessage("RPE must be between 1 and 20"); 
            

        }
    }
}
