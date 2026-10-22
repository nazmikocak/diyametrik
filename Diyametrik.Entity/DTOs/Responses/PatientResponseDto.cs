namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record PatientResponseDto
    {
        public required Guid Id { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required DateOnly BirthDate { get; init; }
        public required MeasurementResponseDto LatestMeasurement { get; init; }
    }
}
