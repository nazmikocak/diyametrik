namespace Hospital.Entities.DTOs.Dashboard
{
    public sealed record PregnancyRange
    {
        public int MinPregnancies { get; init; }
        public int MaxPregnancies { get; init; }
    }
}