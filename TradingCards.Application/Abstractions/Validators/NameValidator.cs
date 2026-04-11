using FluentValidation;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.Abstractions.Validators
{
    public abstract class NameValidator<T> : AbstractValidator<T> 
        where T : IHasName
    {
        protected NameValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }
    }
}
