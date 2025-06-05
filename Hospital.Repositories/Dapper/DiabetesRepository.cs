using Dapper;
using Hospital.Entities.DTOs.Dashboard;
using Hospital.Entities.Models;
using Hospital.Repositories.Contracts;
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


        public async Task<GeneralStatistics?> GetGeneralStatisticsAsync()
        {
            string query = @"
                SELECT 
                    COUNT(Id) AS TotalDiabetes, 
                    ROUND(AVG(CAST(BMI AS FLOAT)), 2) AS AverageBMI, 
                    ROUND(AVG(CAST(Glucose AS FLOAT)), 2) AS AverageGlucose, 
                    ROUND(AVG(CAST(Pregnancies AS FLOAT)), 2) AS AveragePregnancies, 
                    ROUND(AVG(CAST(BloodPressure AS FLOAT)), 2) AS AverageBloodPressure, 
                    ROUND(AVG(CAST(SkinThickness AS FLOAT)), 2) AS AverageSkinThickness 
                FROM Diabetes;
            ";

            return await _connection.QuerySingleOrDefaultAsync<GeneralStatistics>(query, transaction: _transaction);
        }


        public async Task<IEnumerable<RiskSegmentation?>> GetRiskSegmentationAsync() 
        {
            string query = @"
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
                                (0.2 * DATEDIFF(YEAR, DateOfBirth, GETDATE())) +
                                (0.3 * Pregnancies) +
                                (0.5 * Glucose) +
                                (0.2 * BloodPressure) +
                                (0.1 * SkinThickness) +
                                (0.05 * Insulin) +
                                (0.4 * BMI) +
                                (0.01 * DiabetesPedigreeFunction) +
                                5, 2
                            ) AS RiskScore
                        FROM Diabetes
                    ) AS RiskData
                ) AS Categorized
                GROUP BY Categorized.Segment
                ORDER BY
                  CASE Categorized.Segment
                    WHEN 'Düşük' THEN 1
                    WHEN 'Orta' THEN 2
                    WHEN 'Yüksek' THEN 3
                  END;
            ";

            return await _connection.QueryAsync<RiskSegmentation>(query, transaction: _transaction);
        }


        public async Task<IEnumerable<AvgGlucoseByAge?>> GetAverageGlucoseByAgeAsync()
        {
            string query = @"
                SELECT
                  DATEDIFF(YEAR, DateOfBirth, GETDATE()) AS Age,
                  ROUND(AVG(CAST(Glucose AS FLOAT)), 2) AS AvgGlucose
                FROM Diabetes
                GROUP BY DATEDIFF(YEAR, DateOfBirth, GETDATE())
                ORDER BY Age;
            ";

            return await _connection.QueryAsync<AvgGlucoseByAge>(query, transaction: _transaction);
        }


        public async Task<IEnumerable<BmiDistribution?>> GetBmiDistributionAsync()
        {
            string query = @"
                SELECT
                  CASE
                    WHEN BMI < 18.5 THEN 'Zayıf'
                    WHEN BMI >= 18.5 AND BMI < 25 THEN 'Sağlıklı'
                    WHEN BMI >= 25 AND BMI < 30 THEN 'Şişman'
                    WHEN BMI >= 30 AND BMI < 40 THEN 'Obez'
                    WHEN BMI >= 40 THEN 'Aşırı Obez'
                  END AS Category,
                  COUNT(Id) AS Total
                FROM Diabetes
                GROUP BY
                  CASE
                    WHEN BMI < 18.5 THEN 'Zayıf'
                    WHEN BMI >= 18.5 AND BMI < 25 THEN 'Sağlıklı'
                    WHEN BMI >= 25 AND BMI < 30 THEN 'Şişman'
                    WHEN BMI >= 30 AND BMI < 40 THEN 'Obez'
                    WHEN BMI >= 40 THEN 'Aşırı Obez'
                  END
            ";

            return await _connection.QueryAsync<BmiDistribution>(query);
        }


        public async Task<RiskTarget?> GetRiskTargetAsync()
        {
            string query = @"
                SELECT
                    MIN(RiskScore) AS MinScore,
                    MAX(RiskScore) AS MaxScore,
                    ROUND(AVG(RiskScore), 2) AS AvgScore,
                    CASE
                        WHEN ROUND(AVG(RiskScore), 2) < 50 THEN 'Düşük'
                        WHEN ROUND(AVG(RiskScore), 2) BETWEEN 50 AND 100 THEN 'Orta'
                        ELSE 'Yüksek'
                    END AS Category
                FROM (
                    SELECT 
                        ROUND(
                            (0.2 * DATEDIFF(YEAR, DateOfBirth, GETDATE())) +
                            (0.3 * Pregnancies) +
                            (0.5 * Glucose) +
                            (0.2 * BloodPressure) +
                            (0.1 * SkinThickness) +
                            (0.05 * Insulin) +
                            (0.4 * BMI) +
                            (0.01 * DiabetesPedigreeFunction) +
                            5, 2
                        ) AS RiskScore
                    FROM Diabetes
                ) AS RiskData;
            ";

            return await _connection.QuerySingleOrDefaultAsync<RiskTarget>(query, transaction: _transaction);
        }


        public async Task<IEnumerable<BloodPressureByAgeAndBmi?>> GetBloodPressureByAgeAndBmiAsync()
        {
            string query = @"
                SELECT
                  ISNULL(AgeGroup, 'Toplam') AS AgeCategory,
                  ISNULL(BMIGroup, 'Toplam') AS BMICategory,
                  FORMAT(AVG(CAST(BloodPressure AS FLOAT)), 'N2') AS AvgBloodPressure
                FROM (
                  SELECT
                    CASE
                      WHEN DATEDIFF(YEAR, DateOfBirth, GETDATE()) < 30 THEN 'Genç'
                      WHEN DATEDIFF(YEAR, DateOfBirth, GETDATE()) BETWEEN 30 AND 50 THEN 'Orta Yaş'
                      ELSE 'Yaşlı'
                    END AS AgeGroup,
                    CASE
                      WHEN BMI < 18.5 THEN 'Zayıf'
                      WHEN BMI >= 18.5 AND BMI < 25 THEN 'Sağlıklı'
                      WHEN BMI >= 25 AND BMI < 30 THEN 'Şişman'
                      WHEN BMI >= 30 AND BMI < 40 THEN 'Obez'
                      ELSE 'Aşırı Obez'
                    END AS BMIGroup,
                    BloodPressure
                  FROM Diabetes
                ) AS SourceData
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

            return await _connection.QueryAsync<BloodPressureByAgeAndBmi>(query, transaction: _transaction);
        }
        

        public async Task<IEnumerable<BloodPressureByAge?>> GetBloodPressureByAgeAsync()
        {
            string query = @"
                SELECT
                  FLOOR(DATEDIFF(YEAR, DateOfBirth, GETDATE()) / 10) * 10 AS AgeStart,
                  FORMAT(AVG(CAST(BloodPressure AS FLOAT)), 'N2') AS AvgBloodPressure
                FROM Diabetes
                GROUP BY FLOOR(DATEDIFF(YEAR, DateOfBirth, GETDATE()) / 10)
                ORDER BY AgeStart;
            ";

            return await _connection.QueryAsync<BloodPressureByAge>(query, transaction: _transaction);
        }


        public async Task<IEnumerable<GlucoseBmiRiskTarget?>> GetGlucoseBmiRiskTargetAsync()
        {
            string query = @"
                SELECT
	                d.Glucose,
	                CAST(d.BMI AS FLOAT) AS BMI,
	                rs.RiskScore,
	                CASE
		                WHEN rs.RiskScore < 50 THEN 'Düşük'
		                WHEN rs.RiskScore >= 50 AND rs.RiskScore < 100 THEN 'Orta'
		                ELSE 'Yüksek'
	                END AS RiskCategory
                FROM Diabetes d
                CROSS APPLY (
	                SELECT 
		                ROUND(
			                (0.2 * DATEDIFF(YEAR, d.DateOfBirth, GETDATE())) +
			                (0.3 * d.Pregnancies) +
			                (0.5 * d.Glucose) +
			                (0.2 * d.BloodPressure) +
			                (0.1 * d.SkinThickness) +
			                (0.05 * d.Insulin) +
			                (0.4 * CAST(d.BMI AS FLOAT)) +
			                (0.01 * CAST(d.DiabetesPedigreeFunction AS FLOAT)) +
			                5, 2
		                ) AS RiskScore
                ) AS rs
                WHERE CAST(d.BMI AS FLOAT) > 0 AND d.Glucose > 1; 
            ";

            return await _connection.QueryAsync<GlucoseBmiRiskTarget>(query, transaction: _transaction);
        }
    }
}