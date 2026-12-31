namespace HSoft.SurfllarSchool.Domain.Enumerations
{
    public enum RefereeRole
    {
        /// <summary>The central referee responsible for overall match control.</summary>
        MainReferee = 0,

        /// <summary>The first assistant referee operating on one touchline.</summary>
        AssistantReferee1 = 1,

        /// <summary>The second assistant referee operating on the opposite touchline.</summary>
        AssistantReferee2 = 2,

        /// <summary>The fourth official who assists and substitutes when needed.</summary>
        FourthOfficial = 3
    }
}
