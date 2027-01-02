namespace HSoft.SurfllarSchool.Application.Models.Classes
{
    public sealed record UpdateClassPriceRequest
    {
        public decimal Price { get; init; }
    }
}
