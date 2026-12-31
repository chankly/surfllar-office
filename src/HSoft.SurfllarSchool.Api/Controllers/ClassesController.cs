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
