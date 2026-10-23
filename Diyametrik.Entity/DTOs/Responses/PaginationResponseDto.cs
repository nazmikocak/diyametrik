namespace Diyametrik.Entity.DTOs.Responses
{
    public sealed record PaginationResponseDto<T>
    {
        public required List<T> Items { get; init; }
        public required ApiPaginationDto Pagination { get; init; }
    }
}
