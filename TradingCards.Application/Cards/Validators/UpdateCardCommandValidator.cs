using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Cards.Commands;

namespace TradingCards.Application.Cards.Validators
{
    public class UpdateCardCommandValidator : AbstractValidator<UpdateCardCommand>
    {
        public UpdateCardCommandValidator() {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Type).IsInEnum().WithMessage("Type is required.");
            RuleFor(x => x.Category).IsInEnum().WithMessage("Category is required.");
            RuleFor(x => x.Rarity).IsInEnum().WithMessage("Rarity is required.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
            RuleFor(x => x.Currency).NotEmpty().SetValidator(new CurrencyValidator());
        }

    }
}
