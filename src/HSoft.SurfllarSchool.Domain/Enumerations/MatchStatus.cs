namespace HSoft.SurfllarSchool.Domain.Enumerations
{
    /// <summary>
    /// Represents the current state of a match throughout its lifecycle.
    /// </summary>
    public enum MatchStatus
    {
        /// <summary>The match is in a break period not classified as half-time (e.g. between extra time periods).</summary>
        NotInPlayInterval,

        /// <summary>The match start has been delayed but is expected to begin shortly.</summary>
        Delayed,

        /// <summary>The match has been rescheduled to a later date.</summary>
        Postponed,

        /// <summary>The match was abandoned before completion and will not be resumed.</summary>
        Abandoned,

        /// <summary>The match is scheduled and waiting to begin.</summary>
        Pending,

        /// <summary>Team lineups have been submitted and confirmed.</summary>
        LineupReady,

        /// <summary>The match is currently being played (generic live state).</summary>
        Live,

        /// <summary>The first half of regular time is in progress.</summary>
        FirstHalf,

        /// <summary>The first half of extra time is in progress.</summary>
        ExtraTimeFirstHalf,

        /// <summary>The interval between the first and second halves of regular time.</summary>
        HalfTime,

        /// <summary>The interval between the first and second halves of extra time.</summary>
        ExtraTimeHalfTime,

        /// <summary>The second half of regular time is in progress.</summary>
        SecondHalf,

        /// <summary>The second half of extra time is in progress.</summary>
        ExtraTimeSecondHalf,

        /// <summary>The break before extra time begins.</summary>
        PreExtraTime,

        /// <summary>The break before the penalty shootout begins.</summary>
        PrePenaltyShootOut,

        /// <summary>The penalty shootout is in progress.</summary>
        PenaltyShootOut,

        /// <summary>The match has ended after regular time.</summary>
        FullTime,

        /// <summary>The first period of extra time has ended.</summary>
        ExtraFirstTime,

        /// <summary>The second period of extra time has ended.</summary>
        ExtraSecondTime
    }
}