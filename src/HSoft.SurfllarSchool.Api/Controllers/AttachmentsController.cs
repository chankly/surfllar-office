using HSoft.SurfllarSchool.Application.Commands.Enrollments;
using HSoft.SurfllarSchool.Application.Queries.Enrollments;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    public sealed class AttachmentsController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Downloads an attachment file.
        /// </summary>
        [HttpGet("api/attachments/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DownloadAttachmentQuery(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
        }

        /// <summary>
        /// Deletes an attachment record and its stored file.
        /// </summary>
        [HttpDelete("api/attachments/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteAttachmentCommand(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }
    }
}
