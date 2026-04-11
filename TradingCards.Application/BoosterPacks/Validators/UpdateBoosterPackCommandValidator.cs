using FluentValidation;
using TradingCards.Application.Abstractions.Validators;
using TradingCards.Application.BoosterPacks.Commands;
using TradingCards.Application.Cards.Validators;

namespace TradingCards.Application.BoosterPacks.Validators
{
    public class UpdateBoosterPackCommandValidator : IdAndNameValidator<UpdateBoosterPackCommand>
    {
        public UpdateBoosterPackCommandValidator()
        {
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
            RuleFor(x => x.Currency).NotEmpty().SetValidator(new CurrencyValidator());
        }
    }
}
