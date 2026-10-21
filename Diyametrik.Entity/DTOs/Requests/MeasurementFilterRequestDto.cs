using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record MeasurementFilterRequestDto
    {
        [RegularExpression("(From21To30|From31To40|From41To50|From51To60|From61)(,(From21To30|From31To40|From41To50|From51To60|From61))*", ErrorMessage = "Yaş grubu filtresi geçerli değil.")]
        public string? AgeGroups { get; init; }

        [RegularExpression("(Under25|From25To30|From30To35|From35To40|From40)(,(Under25|From25To30|From30To35|From35To40|From40))*", ErrorMessage = "Vücut kitle indeksi filtresi geçerli değil.")]
        public string? BmiGroups { get; init; }

        [RegularExpression("(Under100|From100To139|From140To169|From170)(,(Under100|From100To139|From140To169|From170))*", ErrorMessage = "Glikoz filtresi geçerli değil.")]
        public string? GlucoseGroups { get; init; }

        [RegularExpression("(None|From1To3|From4To7|From8)(,(None|From1To3|From4To7|From8))*", ErrorMessage = "Gebelik sayısı filtresi geçerli değil.")]
        public string? PregnancyGroups { get; init; }

        [RegularExpression("(Low|Medium|High)(,(Low|Medium|High))*", ErrorMessage = "Risk grubu filtresi geçerli değil.")]
        public string? RiskLevels { get; init; }

        [RegularExpression("(true|false)(,(true|false))*", ErrorMessage = "Diyabet tanısı filtresi geçerli değil.")]
        public string? HasDiabetes { get; init; }
    }
}
