namespace HSoft.SurfllarSchool.Application.Models.Matches
{
    public record MatchResponse(Guid Id, string Name, List<MatchRefereeResponse> Referees);

    public record MatchRefereeResponse(Guid Id, string Name);
}
