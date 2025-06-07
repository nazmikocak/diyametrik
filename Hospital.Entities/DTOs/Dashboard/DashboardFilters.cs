namespace Hospital.Entities.DTOs.Dashboard
{
    public class DashboardFilters
    {
        public int? MinPregnancies { get; set; }
        public int? MaxPregnancies { get; set; }
        public string? AgeCategory { get; set; }
        public string? BmiCategory { get; set; } 
        public int? GenderId { get; set; }
    }
}