using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.Models
{
    public sealed class ChatMessage : BaseEntity
    {
        public required string VisitorHash { get; set; }
        public required Guid ConversationId { get; set; }
        public required string Question { get; set; }
        public string? Answer { get; set; }
        public string? Chart { get; set; }
        public required ChatMessageStatus Status { get; set; }
    }
}
