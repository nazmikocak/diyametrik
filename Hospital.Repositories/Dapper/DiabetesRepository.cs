using Dapper;
using Hospital.Entities.DTOs.Dashboard;
using Hospital.Entities.Models;
using Hospital.Repositories.Contracts;
using Hospital.Repositories.Utilities;
using System.Data;

namespace Hospital.Repositories.Dapper
{
    public class DiabetesRepository : RepositoryBase<Diabetes>, IDiabetesRepository
    {
        public DiabetesRepository(IDbConnection connection, IDbTransaction? transaction)
            : base(connection, transaction)
        {
        }


        public async Task<Diabetes?> GetDiabetesByIdAsync(int id)
        {
            return await GetByIdAsync(id);
        }


        public async Task CreateDiabetesAsync(Diabetes diabetes)
        {
            await CreateAsync(diabetes);
        }


        public async Task UpdateDiabetesAsync(Diabetes diabetes)
        {
            await UpdateAsync(diabetes);
        }


        public async Task DeleteDiabetesAsync(Diabetes diabetes)
        {
            await DeleteAsync(diabetes);
        }


        public async Task<Diabetes?> GetDiabetesByPatientIdAsync(int patientId)
        {
            string query = "SELECT * FROM Diabetes WHERE PatientId = @PatientId";

            return await _connection.QueryFirstOrDefaultAsync<Diabetes>(
                query,
                new { PatientId = patientId },
                transaction: _transaction
            );
        }


        public async Task<GeneralStatistics?> GetGeneralStatisticsAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();
            var template = sqlBuilder.AddTemplate($@"
                SELECT
                    COUNT(DISTINCT d.Id) AS TotalDiabetes,
                    ROUND(AVG(NULLIF(CAST(d.BMI AS FLOAT), 0)), 2) AS AverageBMI,
                    ROUND(AVG(NULLIF(CAST(d.Glucose AS FLOAT), 0)), 2) AS AverageGlucose,
                    ROUND(AVG(CAST(d.Pregnancies AS FLOAT)), 2) AS AveragePregnancies,
                    ROUND(AVG(NULLIF(CAST(d.BloodPressure AS FLOAT), 0)), 2) AS AverageBloodPressure,
                    ROUND(AVG(NULLIF(CAST(d.SkinThickness AS FLOAT), 0)), 2) AS AverageSkinThickness
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QuerySingleOrDefaultAsync<GeneralStatistics>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<RiskSegmentation?>> GetRiskSegmentationAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            var template = sqlBuilder.AddTemplate($@"
                WITH FilteredDiabetes AS (
                    SELECT
                        d.DateOfBirth, d.Pregnancies, d.Glucose, d.BloodPressure, d.SkinThickness, d.Insulin,
                        CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI_float,
                        CAST(REPLACE(d.DiabetesPedigreeFunction, ',', '.') AS FLOAT) AS DPF_float
                    FROM Diabetes d
                    LEFT JOIN Patient p ON d.PatientId = p.Id
                    /**where**/
                ),
                RiskScores AS (
                    SELECT
                        ROUND(
                            (0.2 * DATEDIFF(YEAR, fd.DateOfBirth, GETDATE())) +
                            (0.3 * fd.Pregnancies) +
                            (0.5 * fd.Glucose) +
                            (0.2 * fd.BloodPressure) +
                            (0.1 * fd.SkinThickness) +
                            (0.05 * fd.Insulin) +
                            (0.4 * fd.BMI_float) +
                            (0.01 * fd.DPF_float) +
                            5, 2
                        ) AS RiskScore
                    FROM FilteredDiabetes fd
                )
                SELECT
                  Categorized.Segment,
                  COUNT(*) AS Total
                FROM (
                    SELECT
                        CASE
                            WHEN rs.RiskScore >= 100 THEN 'Yüksek'
                            WHEN rs.RiskScore >= 50 AND rs.RiskScore < 100 THEN 'Orta'
                            ELSE 'Düşük'
                        END AS Segment
                    FROM RiskScores rs
                ) AS Categorized
                GROUP BY Categorized.Segment
                ORDER BY
                  CASE Categorized.Segment
                    WHEN 'Düşük' THEN 1
                    WHEN 'Orta' THEN 2
                    WHEN 'Yüksek' THEN 3
                  END;
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<RiskSegmentation>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<AvgGlucoseByAge?>> GetAverageGlucoseByAgeAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();
            var template = sqlBuilder.AddTemplate($@"
                SELECT
                  DATEDIFF(YEAR, d.DateOfBirth, GETDATE()) AS Age,
                  ROUND(AVG(CAST(d.Glucose AS FLOAT)), 2) AS AvgGlucose
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
                GROUP BY DATEDIFF(YEAR, d.DateOfBirth, GETDATE())
                ORDER BY Age;
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<AvgGlucoseByAge>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<BmiDistribution?>> GetBmiDistributionAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            string categoryCaseExpression = @"
                CASE
                    WHEN CAST(d.BMI AS FLOAT) < 18.5 THEN 'Zayıf'
                    WHEN CAST(d.BMI AS FLOAT) >= 18.5 AND CAST(d.BMI AS FLOAT) < 25 THEN 'Sağlıklı'
                    WHEN CAST(d.BMI AS FLOAT) >= 25 AND CAST(d.BMI AS FLOAT) < 30 THEN 'Şişman'
                    WHEN CAST(d.BMI AS FLOAT) >= 30 AND CAST(d.BMI AS FLOAT) < 40 THEN 'Obez'
                    WHEN CAST(d.BMI AS FLOAT) >= 40 THEN 'Aşırı Obez'
                    ELSE 'Diğer'
                END"
            ;
            
            var template = sqlBuilder.AddTemplate($@"
                SELECT
                  ({categoryCaseExpression}) AS Category,
                  COUNT(d.Id) AS Total
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
                GROUP BY
                  ({categoryCaseExpression})
                ORDER BY
                  CASE ({categoryCaseExpression})
                    WHEN 'Zayıf' THEN 1
                    WHEN 'Sağlıklı' THEN 2
                    WHEN 'Şişman' THEN 3
                    WHEN 'Obez' THEN 4
                    WHEN 'Aşırı Obez' THEN 5
                    ELSE 6
                  END ASC;
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<BmiDistribution>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<RiskTarget?> GetRiskTargetAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            var template = sqlBuilder.AddTemplate($@"
                WITH FilteredDiabetes AS (
                    SELECT
                        d.DateOfBirth, d.Pregnancies, d.Glucose, d.BloodPressure, d.SkinThickness, d.Insulin,
                        CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI_float,
                        CAST(REPLACE(d.DiabetesPedigreeFunction, ',', '.') AS FLOAT) AS DPF_float
                    FROM Diabetes d
                    LEFT JOIN Patient p ON d.PatientId = p.Id
                    /**where**/
                ),
                RiskScores AS (
                    SELECT
                        ROUND(
                            (0.2 * DATEDIFF(YEAR, fd.DateOfBirth, GETDATE())) +
                            (0.3 * fd.Pregnancies) +
                            (0.5 * fd.Glucose) +
                            (0.2 * fd.BloodPressure) +
                            (0.1 * fd.SkinThickness) +
                            (0.05 * fd.Insulin) +
                            (0.4 * fd.BMI_float) +
                            (0.01 * fd.DPF_float) +
                            5, 2
                        ) AS RiskScore
                    FROM FilteredDiabetes fd
                )
                SELECT
                    MIN(rs.RiskScore) AS MinScore,
                    MAX(rs.RiskScore) AS MaxScore,
                    ROUND(AVG(rs.RiskScore), 2) AS AvgScore,
                    CASE
                        WHEN ROUND(AVG(rs.RiskScore), 2) < 50 THEN 'Düşük'
                        WHEN ROUND(AVG(rs.RiskScore), 2) >= 50 AND ROUND(AVG(rs.RiskScore), 2) < 100 THEN 'Orta'
                        ELSE 'Yüksek'
                    END AS Category
                FROM RiskScores rs;
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QuerySingleOrDefaultAsync<RiskTarget>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<BloodPressureByAgeAndBmi?>> GetBloodPressureByAgeAndBmiAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            var template = sqlBuilder.AddTemplate($@"
                WITH FilteredDiabetes AS (
                    SELECT
                        d.DateOfBirth,
                        CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI_float,
                        d.BloodPressure
                    FROM Diabetes d
                    LEFT JOIN Patient p ON d.PatientId = p.Id
                    /**where**/
                ),
                SourceDataCategorized AS (
                    SELECT
                        CASE
                          WHEN DATEDIFF(YEAR, fd.DateOfBirth, GETDATE()) < 30 THEN 'Genç'
                          WHEN DATEDIFF(YEAR, fd.DateOfBirth, GETDATE()) BETWEEN 30 AND 50 THEN 'Orta Yaş'
                          ELSE 'Yaşlı'
                        END AS AgeGroup,
                        CASE
                          WHEN fd.BMI_float < 18.5 THEN 'Zayıf'
                          WHEN fd.BMI_float >= 18.5 AND fd.BMI_float < 25 THEN 'Sağlıklı'
                          WHEN fd.BMI_float >= 25 AND fd.BMI_float < 30 THEN 'Şişman'
                          WHEN fd.BMI_float >= 30 AND fd.BMI_float < 40 THEN 'Obez'
                          ELSE 'Aşırı Obez'
                        END AS BMIGroup,
                        fd.BloodPressure
                    FROM FilteredDiabetes fd
                )
                SELECT
                  ISNULL(sdc.AgeGroup, 'Toplam') AS AgeCategory,
                  ISNULL(sdc.BMIGroup, 'Toplam') AS BMICategory,
                  FORMAT(AVG(CAST(sdc.BloodPressure AS FLOAT)), 'N2') AS AvgBloodPressure
                FROM SourceDataCategorized sdc
                GROUP BY GROUPING SETS (
                  (sdc.AgeGroup, sdc.BMIGroup),
                  (sdc.AgeGroup),
                  (sdc.BMIGroup),
                  ()
                )
                ORDER BY
                  GROUPING(sdc.AgeGroup), sdc.AgeGroup,
                  GROUPING(sdc.BMIGroup), sdc.BMIGroup;
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<BloodPressureByAgeAndBmi>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<BloodPressureByAge?>> GetBloodPressureByAgeAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();
            var template = sqlBuilder.AddTemplate($@"
                SELECT
                  FLOOR(DATEDIFF(YEAR, d.DateOfBirth, GETDATE()) / 10) * 10 AS AgeStart,
                  FORMAT(AVG(CAST(d.BloodPressure AS FLOAT)), 'N2') AS AvgBloodPressure
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
                GROUP BY FLOOR(DATEDIFF(YEAR, d.DateOfBirth, GETDATE()) / 10)
                ORDER BY AgeStart;
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<BloodPressureByAge>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<GlucoseBmiRiskTarget?>> GetGlucoseBmiRiskTargetAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            var template = sqlBuilder.AddTemplate($@"
                SELECT
                    d.Glucose,
                    CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI,
                    rs.RiskScore,
                    CASE
                        WHEN rs.RiskScore < 50 THEN 'Düşük'
                        WHEN rs.RiskScore >= 50 AND rs.RiskScore < 100 THEN 'Orta'
                        ELSE 'Yüksek'
                    END AS RiskCategory
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                CROSS APPLY (
                    SELECT
                        ROUND(
                            (0.2 * DATEDIFF(YEAR, d.DateOfBirth, GETDATE())) +
                            (0.3 * d.Pregnancies) +
                            (0.5 * d.Glucose) +
                            (0.2 * d.BloodPressure) +
                            (0.1 * d.SkinThickness) +
                            (0.05 * d.Insulin) +
                            (0.4 * CAST(REPLACE(d.BMI, ',', '.') AS FLOAT)) +
                            (0.01 * CAST(REPLACE(d.DiabetesPedigreeFunction, ',', '.') AS FLOAT)) +
                            5, 2
                        ) AS RiskScore
                ) AS rs
                /**where**/
            ");

            sqlBuilder.Where("CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) > 0 AND d.Glucose > 1");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<GlucoseBmiRiskTarget>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<PregnancyRange?> GetPregnancyRangeAsync()
        {
            string query = @"
                SELECT
                    COALESCE(MIN(Pregnancies), 0) AS MinPregnancies,
                    COALESCE(MAX(Pregnancies), 0) AS MaxPregnancies
                FROM Diabetes
                WHERE Pregnancies >= 0;
            ";

            var range = await _connection.QuerySingleOrDefaultAsync<PregnancyRange>(query, transaction: _transaction);

            if (range == null || range.MaxPregnancies < range.MinPregnancies)
            {
                return new PregnancyRange { MinPregnancies = 0, MaxPregnancies = 20 };
            }

            if (range.MinPregnancies == range.MaxPregnancies)
            {
                return new PregnancyRange
                {
                    MinPregnancies = Math.Max(0, range.MinPregnancies - 1),
                    MaxPregnancies = range.MaxPregnancies + 1
                };
            }

            return range;
        }
    }
}