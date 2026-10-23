using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.Enums;

namespace Diyametrik.Service.Utilities
{
    /// <summary>
    /// Turns filters into a short text that is the same for the same choices, whatever their order.
    /// </summary>
    public static class FilterKeyBuilder
    {
        public static string Build(MeasurementFilterRequestDto filter)
        {
            return string.Join(';', new[]
            {
                CreatePart<AgeGroup>("age", filter.AgeGroups),
                CreatePart<BmiGroup>("bmi", filter.BmiGroups),
                CreatePart<GlucoseGroup>("glucose", filter.GlucoseGroups),
                CreatePart<PregnancyGroup>("pregnancy", filter.PregnancyGroups),
                CreatePart<RiskLevel>("risk", filter.RiskLevels),
                bool.TryParse(filter.HasDiabetes, out var hasDiabetes) ? $"diabetes:{hasDiabetes}" : null
            }.Where(part => part is not null));
        }


        private static string? CreatePart<T>(string name, string? choices) where T : struct, Enum
        {
            if (string.IsNullOrEmpty(choices))
            {
                return null;
            }

            var numbers = choices.Split(',').Select(choice => Convert.ToInt32(Enum.Parse<T>(choice))).Distinct().Order();
            return $"{name}:{string.Join(',', numbers)}";
        }
    }
}
