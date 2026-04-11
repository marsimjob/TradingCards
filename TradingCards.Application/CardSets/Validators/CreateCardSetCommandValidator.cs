using FluentValidation;
using TradingCards.Application.Abstractions.Validators;
using TradingCards.Application.CardSets.Commands;

namespace TradingCards.Application.CardSets.Validators
{
    public class CreateCardSetCommandValidator : NameValidator<CreateCardSetCommand>
    {
        public CreateCardSetCommandValidator()
        {
            RuleFor(x => x.ReleaseDate).NotEmpty().WithMessage("Has to have release date");
        }
    }
}
