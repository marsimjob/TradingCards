using FluentValidation;
namespace TradingCards.Application.Cards.Validators
{
    public class CurrencyValidator : AbstractValidator<string>
    {
        private static readonly string[] ValidCurrencies = { "USD", "EUR", "GBP" };

        public CurrencyValidator()
        {
            RuleFor(x => x)
                .Must(c => ValidCurrencies.Contains(c))
                .WithMessage("Currency must be USD, EUR or GBP.");
        }
    }
}
