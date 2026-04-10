using FluentValidation;
using TradingCards.Application.CardSets.Commands;

namespace TradingCards.Application.CardSets.Validators
{
    public class CreateCardSetCommandValidator : AbstractValidator<CreateCardSetCommand>
    {
        public CreateCardSetCommandValidator() {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Card Set needs a name");
            RuleFor(x => x.ReleaseDate).NotEmpty().WithMessage("Has to have release date");
        }
    }
}
