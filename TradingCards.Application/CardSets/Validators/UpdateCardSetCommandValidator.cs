using FluentValidation;
using TradingCards.Application.Abstractions.Validators;
using TradingCards.Application.CardSets.Commands;

namespace TradingCards.Application.CardSets.Validators
{
    public class UpdateCardSetCommandValidator : IdAndNameValidator<UpdateCardSetCommand>
    {
        public UpdateCardSetCommandValidator()
        {
            RuleFor(x => x.ReleaseDate).NotEmpty().WithMessage("Release date is required.");
        }
    }
}
