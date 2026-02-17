using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderPlatform.Application.Orders.Commands;
using OrderPlatform.Application.Orders.Queries;

namespace OrderPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderCommand command)
        {
            var orderId = await _mediator.Send(command);
            return CreatedAtAction(nameof(Create), new { id = orderId }, orderId);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetOrderByIdQuery(id));

            if (result is null)
                return NotFound();

            return Ok(result);
        }
        [HttpPut("{id}/pay")]
        public async Task<IActionResult> Pay(Guid id)
        {
            await _mediator.Send(new PayOrderCommand(id));
            return NoContent();
        }

    }
}