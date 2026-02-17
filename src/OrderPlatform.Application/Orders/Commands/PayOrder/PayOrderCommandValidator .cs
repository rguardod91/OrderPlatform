using FluentValidation;

namespace OrderPlatform.Application.Orders.Commands.PayOrder
{
    public class PayOrderCommandValidator : AbstractValidator<PayOrderCommand>
    {
        public PayOrderCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEmpty();
        }
    }
}