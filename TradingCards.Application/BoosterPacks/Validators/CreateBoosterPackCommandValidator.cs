using FluentValidation;
using TradingCards.Application.Abstractions.Validators;
using TradingCards.Application.BoosterPacks.Commands;
using TradingCards.Application.Cards.Validators;

namespace TradingCards.Application.BoosterPacks.Validators
{
    public class CreateBoosterPackCommandValidator : NameValidator<CreateBoosterPackCommand>
    {
        public CreateBoosterPackCommandValidator()
        {
            RuleFor(x => x.CardSetId).NotEmpty().WithMessage("CardSetId is required.");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
            RuleFor(x => x.Currency).NotEmpty().SetValidator(new CurrencyValidator());
        }
    }
}
