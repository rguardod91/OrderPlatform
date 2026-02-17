using FluentValidation;
using OrderPlatform.Application.Orders.Commands;

namespace OrderPlatform.Persistence.Configurations
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty();

            RuleFor(x => x.Items)
                .NotEmpty();

            RuleForEach(x => x.Items).ChildRules(items =>
            {
                items.RuleFor(i => i.ProductName).NotEmpty();
                items.RuleFor(i => i.UnitPrice).GreaterThan(0);
                items.RuleFor(i => i.Quantity).GreaterThan(0);
            });
        }
    }
}