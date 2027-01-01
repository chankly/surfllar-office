namespace HSoft.SurfllarSchool.Application.Options
{
    public class ApplicationOptions
    {
        public StorageOptions StorageOptions { get; set; } = new();
        public SeedOptions SeedOptions { get; set; } = new();
        public CorsOptions CorsOptions { get; set; } = new();
    }
}
