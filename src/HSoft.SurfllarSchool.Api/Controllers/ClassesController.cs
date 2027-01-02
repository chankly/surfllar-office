using HSoft.SurfllarSchool.Application.Commands.Classes;
using HSoft.SurfllarSchool.Application.Models.Classes;
using HSoft.SurfllarSchool.Application.Queries.Classes;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    [Route("api/classes")]
    public sealed class ClassesController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Schedules a new surf class.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateClassRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateClassCommand(request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Created($"/api/classes/{result.Value}", new { id = result.Value });
        }

        /// <summary>
        /// Gets a non-deleted surf class by its identifier.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetClassQuery(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Lists surf classes with optional date range, spot, monitor and deleted filters.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> List([FromQuery] ListClassesRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ListClassesQuery(
                    request.From,
                    request.To,
                    request.Spot,
                    request.MonitorId,
                    request.IncludeDeleted,
                    request.Page,
                    request.PageSize),
                cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Updates the price of a non-deleted surf class.
        /// </summary>
        [HttpPut("{id:guid}/price")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePrice(Guid id, [FromBody] UpdateClassPriceRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateClassPriceCommand(id, request.Price), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }

        /// <summary>
        /// Soft-deletes a surf class when it has no enrollments.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteClassCommand(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }
    }
}
