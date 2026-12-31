using HSoft.SurfllarSchool.Application.Commands.Matches;
using HSoft.SurfllarSchool.Application.Models.Matches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MatchesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Creates a new match. Referees are assigned through a separate endpoint.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateMatchRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateMatchCommand(request), cancellationToken);

            if (result.IsFailure)
                return Problem(detail: result.Error);

            return Created($"/matches/{result.Value}", result.Value);
        }
    }
}
