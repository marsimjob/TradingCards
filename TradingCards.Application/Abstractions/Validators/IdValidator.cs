using FluentValidation;
using TradingCards.Application.Abstractions.Interfaces;

namespace TradingCards.Application.Abstractions.Validators
{
    public abstract class IdValidator<T> : AbstractValidator<T> where T : IHasId
    {
        protected IdValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
