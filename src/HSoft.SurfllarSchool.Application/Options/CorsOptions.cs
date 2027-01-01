namespace HSoft.SurfllarSchool.Application.Options
{
    public class CorsOptions
    {
        public const string SectionName = "Cors";

        public string[] AllowedOrigins { get; set; } = [];
    }
}
