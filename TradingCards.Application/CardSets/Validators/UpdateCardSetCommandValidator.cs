using FluentValidation;
using TradingCards.Application.CardSets.Commands;

namespace TradingCards.Application.CardSets.Validators
{
    public class UpdateCardSetCommandValidator : AbstractValidator<UpdateCardSetCommand>
    {
        public UpdateCardSetCommandValidator() 
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.ReleaseDate).NotEmpty().WithMessage("Release date is required.");
        }
    }
}
