using FluentValidation;

namespace Tikecito.Application.UseCases.Desks.Commands.CreateDesk
{
    public class ValidatorCreateDesk : AbstractValidator<CommandCreateDesk>
    {
        public ValidatorCreateDesk()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{Name} cannot be empty")
                .NotNull().WithMessage("{Name} cannot be null");
        }
    }
}
