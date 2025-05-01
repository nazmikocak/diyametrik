namespace Hospital.Entities.Models
{
    public abstract class EntityBase
    {
        public required int Id { get; set; }

        public required DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }
    }
}