using FluentValidation;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.Abstractions.Validators
{
    public abstract class IdAndNameValidator<T> : AbstractValidator<T> 
        where T : IHasId, IHasName
    {
        protected IdAndNameValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }
    }
}
