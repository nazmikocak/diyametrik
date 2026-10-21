namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record ComparisonRequestDto
    {
        public MeasurementFilterRequestDto First { get; init; } = new();
        public MeasurementFilterRequestDto Second { get; init; } = new();
    }
}
