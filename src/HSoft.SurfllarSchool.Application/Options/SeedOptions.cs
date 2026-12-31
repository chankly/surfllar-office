namespace HSoft.SurfllarSchool.Application.Options
{
    public class SeedOptions
    {
        public const string SectionName = "Seed";

        public FirstMonitorSeedOptions? FirstMonitor { get; set; }
    }

    public class FirstMonitorSeedOptions
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
