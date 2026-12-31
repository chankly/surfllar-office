using HSoft.SurfllarSchool.Application.Commands.Students;
using HSoft.SurfllarSchool.Application.Models.Students;
using HSoft.SurfllarSchool.Application.Queries.Students;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    [Route("api/students")]
    public sealed class StudentsController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Registers a new student.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateStudentRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateStudentCommand(request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Created($"/api/students/{result.Value}", new { id = result.Value });
        }

        /// <summary>
        /// Lists students with optional email and name filters.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> List([FromQuery] ListStudentsRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ListStudentsQuery(request.Email, request.Name, request.Page, request.PageSize),
                cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Gets a student by its identifier.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStudentQuery(id), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }

        /// <summary>
        /// Updates an existing student.
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateStudentCommand(id, request), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return NoContent();
        }
    }
}
