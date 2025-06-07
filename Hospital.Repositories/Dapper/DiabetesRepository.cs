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
                    ROUND(AVG(CAST(REPLACE(d.BMI, ',', '.') AS FLOAT)), 2) AS AverageBMI,
                    ROUND(AVG(CAST(d.Glucose AS FLOAT)), 2) AS AverageGlucose,
                    ROUND(AVG(CAST(d.Pregnancies AS FLOAT)), 2) AS AveragePregnancies,
                    ROUND(AVG(CAST(d.BloodPressure AS FLOAT)), 2) AS AverageBloodPressure,
                    ROUND(AVG(CAST(d.SkinThickness AS FLOAT)), 2) AS AverageSkinThickness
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

            var riskDataSourceQuery = new SqlBuilder();
            var riskDataSourceTemplate = riskDataSourceQuery.AddTemplate($@"
                SELECT
                    d.Id, d.DateOfBirth, d.Pregnancies, d.Glucose, d.BloodPressure, d.SkinThickness, d.Insulin,
                    CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI_float, -- Virgül düzeltmesi ve alias
                    CAST(REPLACE(d.DiabetesPedigreeFunction, ',', '.') AS FLOAT) AS DPF_float -- Virgül düzeltmesi ve alias
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
            ");

            QueryHelper.AddFiltersToQuery(riskDataSourceQuery, filters, parameters, "d", "p");

            string query = $@"
                SELECT
                  Categorized.Segment,
                  COUNT(*) AS Total
                FROM (
                    SELECT
                        CASE
                            WHEN RiskScore >= 100 THEN 'Yüksek'
                            WHEN RiskScore BETWEEN 50 AND 99.99 THEN 'Orta'
                            ELSE 'Düşük'
                        END AS Segment
                    FROM (
                        SELECT
                            ROUND(
                                (0.2 * DATEDIFF(YEAR, Source.DateOfBirth, GETDATE())) +
                                (0.3 * Source.Pregnancies) +
                                (0.5 * Source.Glucose) +
                                (0.2 * Source.BloodPressure) +
                                (0.1 * Source.SkinThickness) +
                                (0.05 * Source.Insulin) +
                                (0.4 * Source.BMI_float) +       -- Alias kullanıldı
                                (0.01 * Source.DPF_float) +      -- Alias kullanıldı
                                5, 2
                            ) AS RiskScore
                        FROM ({riskDataSourceTemplate.RawSql}) AS Source -- Filtrelenmiş veri kaynağı
                    ) AS RiskData
                ) AS Categorized
                GROUP BY Categorized.Segment
                ORDER BY
                  CASE Categorized.Segment
                    WHEN 'Düşük' THEN 1 WHEN 'Orta' THEN 2 WHEN 'Yüksek' THEN 3
                  END;
            ";

            return await _connection.QueryAsync<RiskSegmentation>(query, parameters, transaction: _transaction);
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
            var template = sqlBuilder.AddTemplate($@"
                SELECT
                  CASE
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 18.5 THEN 'Zayıf'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 18.5 AND CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 25 THEN 'Sağlıklı'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 25 AND CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 30 THEN 'Şişman'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 30 AND CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 40 THEN 'Obez'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 40 THEN 'Aşırı Obez'
                  END AS Category,
                  COUNT(d.Id) AS Total
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
                GROUP BY
                  CASE
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 18.5 THEN 'Zayıf'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 18.5 AND CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 25 THEN 'Sağlıklı'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 25 AND CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 30 THEN 'Şişman'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 30 AND CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) < 40 THEN 'Obez'
                    WHEN CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) >= 40 THEN 'Aşırı Obez'
                  END
            ");

            QueryHelper.AddFiltersToQuery(sqlBuilder, filters, parameters, "d", "p");

            return await _connection.QueryAsync<BmiDistribution>(template.RawSql, parameters, transaction: _transaction);
        }


        public async Task<RiskTarget?> GetRiskTargetAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            var riskDataSourceQuery = new SqlBuilder();
            var riskDataSourceTemplate = riskDataSourceQuery.AddTemplate($@"
                SELECT
                    d.DateOfBirth, d.Pregnancies, d.Glucose, d.BloodPressure, d.SkinThickness, d.Insulin,
                    CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI_float,
                    CAST(REPLACE(d.DiabetesPedigreeFunction, ',', '.') AS FLOAT) AS DPF_float
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
            ");

            QueryHelper.AddFiltersToQuery(riskDataSourceQuery, filters, parameters, "d", "p");

            string query = $@"
                SELECT
                    MIN(RiskScore) AS MinScore,
                    MAX(RiskScore) AS MaxScore,
                    ROUND(AVG(RiskScore), 2) AS AvgScore,
                    CASE
                        WHEN ROUND(AVG(RiskScore), 2) < 50 THEN 'Düşük'
                        WHEN ROUND(AVG(RiskScore), 2) BETWEEN 50 AND 99.99 THEN 'Orta' -- Sınır düzeltmesi
                        ELSE 'Yüksek'
                    END AS Category
                FROM (
                    SELECT
                        ROUND(
                            (0.2 * DATEDIFF(YEAR, Source.DateOfBirth, GETDATE())) +
                            (0.3 * Source.Pregnancies) +
                            (0.5 * Source.Glucose) +
                            (0.2 * Source.BloodPressure) +
                            (0.1 * Source.SkinThickness) +
                            (0.05 * Source.Insulin) +
                            (0.4 * Source.BMI_float) +
                            (0.01 * Source.DPF_float) +
                            5, 2
                        ) AS RiskScore
                    FROM ({riskDataSourceTemplate.RawSql}) AS Source -- Filtrelenmiş veri kaynağı
                ) AS RiskData;
            ";

            return await _connection.QuerySingleOrDefaultAsync<RiskTarget>(query, parameters, transaction: _transaction);
        }


        public async Task<IEnumerable<BloodPressureByAgeAndBmi?>> GetBloodPressureByAgeAndBmiAsync(DashboardFilters? filters = null)
        {
            var sqlBuilder = new SqlBuilder();
            var parameters = new DynamicParameters();

            var sourceDataQuery = new SqlBuilder();
            var sourceDataTemplate = sourceDataQuery.AddTemplate($@"
                SELECT
                    d.DateOfBirth,
                    CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI_float, -- Virgül düzeltmesi
                    d.BloodPressure
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
            ");

            QueryHelper.AddFiltersToQuery(sourceDataQuery, filters, parameters, "d", "p");

            string query = $@"
                SELECT
                  ISNULL(AgeGroup, 'Toplam') AS AgeCategory,
                  ISNULL(BMIGroup, 'Toplam') AS BMICategory,
                  FORMAT(AVG(CAST(FilteredSource.BloodPressure AS FLOAT)), 'N2') AS AvgBloodPressure
                FROM (
                  SELECT
                    CASE
                      WHEN DATEDIFF(YEAR, FilteredSource.DateOfBirth, GETDATE()) < 30 THEN 'Genç'
                      WHEN DATEDIFF(YEAR, FilteredSource.DateOfBirth, GETDATE()) BETWEEN 30 AND 50 THEN 'Orta Yaş'
                      ELSE 'Yaşlı'
                    END AS AgeGroup,
                    CASE
                      WHEN FilteredSource.BMI_float < 18.5 THEN 'Zayıf'
                      WHEN FilteredSource.BMI_float >= 18.5 AND FilteredSource.BMI_float < 25 THEN 'Sağlıklı'
                      WHEN FilteredSource.BMI_float >= 25 AND FilteredSource.BMI_float < 30 THEN 'Şişman'
                      WHEN FilteredSource.BMI_float >= 30 AND FilteredSource.BMI_float < 40 THEN 'Obez'
                      ELSE 'Aşırı Obez'
                    END AS BMIGroup,
                    FilteredSource.BloodPressure
                  FROM ({sourceDataTemplate.RawSql}) AS FilteredSource
                ) AS SourceDataCategorized
                GROUP BY GROUPING SETS (
                  (AgeGroup, BMIGroup),
                  (AgeGroup),
                  (BMIGroup),
                  ()
                )
                ORDER BY
                  GROUPING(AgeGroup), AgeGroup,
                  GROUPING(BMIGroup), BMIGroup;
            ";

            return await _connection.QueryAsync<BloodPressureByAgeAndBmi>(query, parameters, transaction: _transaction);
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

            var mainQuery = new SqlBuilder();
            var mainTemplate = mainQuery.AddTemplate($@"
                FROM Diabetes d
                LEFT JOIN Patient p ON d.PatientId = p.Id
                /**where**/
            ");

            QueryHelper.AddFiltersToQuery(mainQuery, filters, parameters, "d", "p");

            string query = $@"
                SELECT
                    d.Glucose,
                    CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) AS BMI,
                    rs.RiskScore,
                    CASE
                        WHEN rs.RiskScore < 50 THEN 'Düşük'
                        WHEN rs.RiskScore >= 50 AND rs.RiskScore < 100 THEN 'Orta' -- Sınır düzeltmesi
                        ELSE 'Yüksek'
                    END AS RiskCategory
                {mainTemplate.RawSql} -- Filtrelenmiş FROM ve JOIN kısmı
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
                WHERE CAST(REPLACE(d.BMI, ',', '.') AS FLOAT) > 0 AND d.Glucose > 1;
            ";

            return await _connection.QueryAsync<GlucoseBmiRiskTarget>(query, parameters, transaction: _transaction);
        }
    }
}
