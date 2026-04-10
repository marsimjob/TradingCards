using FluentValidation;
using TradingCards.Application.Cards.Commands;

namespace TradingCards.Application.Cards.Validators
{
    public class CreateCardCommandValidator : AbstractValidator<CreateCardCommand>
    {
        public CreateCardCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Type).NotEmpty().WithMessage("Type is required.");
            RuleFor(x => x.Category).IsInEnum().WithMessage("Category is required.");
            RuleFor(x => x.Rarity).IsInEnum().WithMessage("Rarity is required.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
            RuleFor(x => x.Currency).NotEmpty().SetValidator(new CurrencyValidator());
        }
    }
}