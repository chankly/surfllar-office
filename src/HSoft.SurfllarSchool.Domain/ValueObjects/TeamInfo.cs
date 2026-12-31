using HSoft.SurfllarSchool.Domain.Primitives;

namespace HSoft.SurfllarSchool.Domain.ValueObjects
{
    public sealed class TeamInfo : ValueObject
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Abbreviation { get; private set; } = string.Empty;
        public int? Score { get; private set; }

        private TeamInfo() { }

        public static TeamInfo Create(Guid id, string name, string abbreviation, int? score = null) =>
            new() { Id = id, Name = name, Abbreviation = abbreviation, Score = score };

        public TeamInfo WithScore(int score) =>
            Create(Id, Name, Abbreviation, score);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Id;
            yield return Name;
            yield return Abbreviation;
            yield return Score.HasValue ? Score.Value : DBNull.Value;
        }
    }
}
