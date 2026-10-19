using Diyametrik.Entity.Enums;

namespace Diyametrik.Entity.Models
{
    public sealed class Visit : BaseEntity
    {
        public required string VisitorHash { get; set; }
        public required string Path { get; set; }
        public string? ReferrerHost { get; set; }
        public required DeviceType Device { get; set; }
    }
}
