using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record RiskSimulationRequestDto
    {
        [Range(40, 600, ErrorMessage = "Glikoz 40 ile 600 arasında olmalıdır.")]
        public int? Glucose { get; init; }

        [Range(10.0, 80.0, ErrorMessage = "Vücut kitle indeksi 10 ile 80 arasında olmalıdır.")]
        public decimal? Bmi { get; init; }

        [Range(21, 120, ErrorMessage = "Yaş 21 ile 120 arasında olmalıdır.")]
        public int? Age { get; init; }
    }
}
