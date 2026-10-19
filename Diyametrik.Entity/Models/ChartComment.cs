namespace Diyametrik.Entity.Models
{
    public sealed class ChartComment : BaseEntity
    {
        public Guid? PatientId { get; set; }
        public required string ChartType { get; set; }
        public required string FilterKey { get; set; }
        public required string Content { get; set; }
    }
}
