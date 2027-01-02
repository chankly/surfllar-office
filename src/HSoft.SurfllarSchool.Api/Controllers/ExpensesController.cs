using HSoft.SurfllarSchool.Application.Commands.Expenses;
using HSoft.SurfllarSchool.Application.Models.Expenses;
using HSoft.SurfllarSchool.Application.Queries.Expenses;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    public sealed class ExpensesController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Registers a new expense.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateExpenseRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateExpenseCommand(request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Created($"/api/expenses/{result.Value}", new { id = result.Value });
        }

        /// <summary>
        /// Lists expenses with optional date range and type filters, including the filtered total amount.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> List([FromQuery] ListExpensesRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ListExpensesQuery(request.From, request.To, request.Type, request.Page, request.PageSize),
                cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Updates an existing non-deleted expense.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExpenseRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateExpenseCommand(id, request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }

        /// <summary>
        /// Soft-deletes an expense.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteExpenseCommand(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }
    }
}
