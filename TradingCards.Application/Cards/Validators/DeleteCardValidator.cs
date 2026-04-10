using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingCards.Application.Cards.Commands;

namespace TradingCards.Application.Cards.Validators
{
    public class DeleteCardValidator : AbstractValidator<DeleteCardCommand>
    {
        public DeleteCardValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
