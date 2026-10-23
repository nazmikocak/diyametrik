namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record QueryResultResponseDto
    {
        public required IReadOnlyList<string> Columns { get; init; }
        public required IReadOnlyList<IReadOnlyList<object?>> Rows { get; init; }
        public required bool IsTruncated { get; init; }
    }
}
