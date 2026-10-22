namespace Diyametrik.Entity.Models
{
    public sealed class Patient : BaseEntity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateOnly BirthDate { get; set; }
        public Measurement? LatestMeasurement { get; set; }
    }
}
