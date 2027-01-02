using HSoft.SurfllarSchool.Application.Models.Statistics;
using HSoft.SurfllarSchool.Application.Queries.Statistics;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SurfllarSchool.Api.Controllers
{
    [ApiController]
    [Route("api/statistics")]
    public sealed class StatisticsController(IMediator mediator) : ApiControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Gets business statistics for an inclusive date range.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Get([FromQuery] GetStatisticsRequest request, CancellationToken cancellationToken)
        {
            if (request.From is null || request.To is null)
                return Problem(detail: "Both from and to dates are required.", statusCode: StatusCodes.Status400BadRequest);

            var result = await _mediator.Send(new GetStatisticsQuery(request.From.Value, request.To.Value), cancellationToken);

            if (result.IsFailure)
                return ProblemFrom(result.Error);

            return Ok(result.Value);
        }
    }
}
