namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ChatMessageToolResponseDto
    {
        public required string Tool { get; init; }
    }
}
