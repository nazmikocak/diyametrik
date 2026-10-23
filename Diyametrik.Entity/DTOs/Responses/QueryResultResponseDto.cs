namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record QueryResultResponseDto
    {
        public required List<string> Columns { get; init; }
        public required List<List<object?>> Rows { get; init; }
        public required bool IsTruncated { get; init; }
    }
}
