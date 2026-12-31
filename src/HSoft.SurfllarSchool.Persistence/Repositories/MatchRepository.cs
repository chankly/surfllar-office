using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Entities.Matches;

namespace HSoft.SurfllarSchool.Persistence.Repositories
{
    public class MatchRepository(MyCompanyDbContext dbContext) : BaseRepository<Match>(dbContext), IMatchRepository
    {

    }
}
