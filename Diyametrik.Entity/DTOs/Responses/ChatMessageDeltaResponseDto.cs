namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record ChatMessageDeltaResponseDto
    {
        public required string Text { get; init; }
    }
}
