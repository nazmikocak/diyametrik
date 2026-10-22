using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record AgeGroupValueResponseDto
    {
        public required MeasurementType MeasurementType { get; init; }
        public required decimal MeasurementValue { get; init; }
        public required int PatientCount { get; init; }
        public required decimal LowerShare { get; init; }
        public required bool IsPatient { get; init; }
    }
}
