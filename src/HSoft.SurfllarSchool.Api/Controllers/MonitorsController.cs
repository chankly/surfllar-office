using HSoft.SurfllarSchool.Application.Commands.Monitors;
using HSoft.SurfllarSchool.Application.Models.Monitors;
using HSoft.SurfllarSchool.Application.Queries.Monitors;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    [Route("api/monitors")]
    public sealed class MonitorsController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Registers a new monitor and its Identity user account.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateMonitorRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateMonitorCommand(request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Created($"/api/monitors/{result.Value}", new { id = result.Value });
        }

        /// <summary>
        /// Lists active monitors with optional email and name filters.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> List([FromQuery] ListMonitorsRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ListMonitorsQuery(request.Email, request.Name, request.Page, request.PageSize),
                cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Soft-deletes a monitor when it has no non-deleted classes scheduled within the next 3 hours.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteMonitorCommand(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }

        /// <summary>
        /// Uploads or replaces the photo of a monitor.
        /// </summary>
        [HttpPut("{id:guid}/photo")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadPhoto(Guid id, IFormFile? file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return Problem(detail: "A non-empty photo file is required.", statusCode: StatusCodes.Status400BadRequest);

            await using var stream = file.OpenReadStream();
            var result = await _mediator.Send(
                new SetMonitorPhotoCommand(id, file.FileName, file.ContentType ?? "application/octet-stream", file.Length, stream),
                cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }

        /// <summary>
        /// Downloads the photo of a monitor.
        /// </summary>
        [HttpGet("{id:guid}/photo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPhoto(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetMonitorPhotoQuery(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return File(result.Value.Content, result.Value.ContentType);
        }

        /// <summary>
        /// Deletes the photo of a monitor.
        /// </summary>
        [HttpDelete("{id:guid}/photo")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePhoto(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteMonitorPhotoCommand(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }
    }
}
