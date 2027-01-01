using HSoft.SurfllarSchool.Application.Commands.Enrollments;
using HSoft.SurfllarSchool.Application.Models.Enrollments;
using HSoft.SurfllarSchool.Application.Queries.Enrollments;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    public sealed class EnrollmentsController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Lists the enrollments (students) of a class.
        /// </summary>
        [HttpGet("api/classes/{classId:guid}/enrollments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListByClass(Guid classId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ListEnrollmentsQuery(classId), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Lists all enrollments (classes) of a student, ordered by class date descending.
        /// </summary>
        [HttpGet("api/students/{studentId:guid}/enrollments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListByStudent(Guid studentId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ListStudentEnrollmentsQuery(studentId), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Enrolls a student in a class.
        /// </summary>
        [HttpPost("api/classes/{classId:guid}/enrollments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(Guid classId, [FromBody] CreateEnrollmentRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateEnrollmentCommand(classId, request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return StatusCode(StatusCodes.Status201Created, new { id = result.Value });
        }

        /// <summary>
        /// Changes the status of an enrollment.
        /// </summary>
        [HttpPatch("api/enrollments/{id:guid}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateEnrollmentStatusRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateEnrollmentStatusCommand(id, request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }

        /// <summary>
        /// Updates the optional comment of an enrollment.
        /// </summary>
        [HttpPut("api/enrollments/{id:guid}/comment")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] UpdateEnrollmentCommentRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateEnrollmentCommentCommand(id, request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }

        /// <summary>
        /// Uploads a photo or video attachment to an enrollment.
        /// </summary>
        [HttpPost("api/enrollments/{id:guid}/attachments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadAttachment(Guid id, IFormFile? file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return Problem(detail: "A non-empty file is required.", statusCode: StatusCodes.Status400BadRequest);

            await using var stream = file.OpenReadStream();
            var result = await _mediator.Send(
                new UploadAttachmentCommand(
                    id,
                    file.FileName,
                    file.ContentType ?? "application/octet-stream",
                    file.Length,
                    stream),
                cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Created($"/api/attachments/{result.Value.Id}", result.Value);
        }

        /// <summary>
        /// Lists the attachments of an enrollment.
        /// </summary>
        [HttpGet("api/enrollments/{id:guid}/attachments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ListAttachments(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ListAttachmentsQuery(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }
    }
}
