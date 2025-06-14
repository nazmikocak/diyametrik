using Dapper;
using Hospital.Entities.DTOs.Dashboard;

namespace Hospital.Repositories.Utilities
{
    internal class QueryHelper
    {
        public static void AddFiltersToQuery(SqlBuilder builder, DashboardFilters? filters, DynamicParameters parameters, string diabetesTableAlias = "d", string patientTableAlias = "p")
        {
            if (filters == null) return;
            List<string> whereClauses = new List<string>();

            if (filters.MinPregnancies.HasValue && (filters.MinPregnancies.Value > 0 || (filters.MinPregnancies.Value == 0 && filters.MaxPregnancies.HasValue && filters.MaxPregnancies.Value == 0)))
            {
                whereClauses.Add($"{diabetesTableAlias}.Pregnancies >= @MinPregnancies");
                parameters.Add("MinPregnancies", filters.MinPregnancies.Value);
            }

            if (filters.MaxPregnancies.HasValue && (filters.MaxPregnancies.Value < 20 || (filters.MaxPregnancies.Value == 20 && filters.MinPregnancies.HasValue && filters.MinPregnancies.Value == 20)))
            {
                whereClauses.Add($"{diabetesTableAlias}.Pregnancies <= @MaxPregnancies");
                parameters.Add("MaxPregnancies", filters.MaxPregnancies.Value);
            }

            if (!string.IsNullOrEmpty(filters.AgeCategory))
            {
                string ageCondition = filters.AgeCategory switch
                {
                    "Genç" => $"DATEDIFF(YEAR, {diabetesTableAlias}.DateOfBirth, GETDATE()) < 30",
                    "Orta Yaş" => $"DATEDIFF(YEAR, {diabetesTableAlias}.DateOfBirth, GETDATE()) BETWEEN 30 AND 50",
                    "Yaşlı" => $"DATEDIFF(YEAR, {diabetesTableAlias}.DateOfBirth, GETDATE()) > 50",
                    _ => ""
                };
                if (!string.IsNullOrEmpty(ageCondition)) whereClauses.Add($"({ageCondition})");
            }

            if (!string.IsNullOrEmpty(filters.BmiCategory))
            {
                string bmiBase = $"CAST(REPLACE({diabetesTableAlias}.BMI, ',', '.') AS FLOAT)";
                string bmiCondition = filters.BmiCategory switch
                {
                    "Zayıf" => $"{bmiBase} < 18.5",
                    "Sağlıklı" => $"{bmiBase} >= 18.5 AND {bmiBase} < 25",
                    "Şişman" => $"{bmiBase} >= 25 AND {bmiBase} < 30",
                    "Obez" => $"{bmiBase} >= 30 AND {bmiBase} < 40",
                    "Aşırı Obez" => $"{bmiBase} >= 40",
                    _ => ""
                };
                if (!string.IsNullOrEmpty(bmiCondition)) whereClauses.Add($"({bmiCondition})");
            }

            if (filters.GenderId.HasValue)
            {
                whereClauses.Add($"{patientTableAlias}.GenderId = @GenderId");
                parameters.Add("GenderId", filters.GenderId.Value);
            }

            if (whereClauses.Any()) builder.Where(string.Join(" AND ", whereClauses));
        }
    }
}