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


        public async Task<IEnumerable<RiskSegmentation>> GetRiskSegmentationAsync() 
        {
            string query = @"
                SELECT
                  CASE
                    WHEN Glucose >= 140 OR BMI >= 35 OR DiabetesPedigreeFunction >= 0.8 THEN 'Yüksek'
                    WHEN Glucose BETWEEN 100 AND 139 OR BMI BETWEEN 30 AND 34.9 THEN 'Orta'
                    ELSE 'Düşük'
                  END AS RiskSegment,
                  COUNT(Id) AS Total
                FROM Diabetes
                GROUP BY
                  CASE
                    WHEN Glucose >= 140 OR BMI >= 35 OR DiabetesPedigreeFunction >= 0.8 THEN 'Yüksek'
                    WHEN Glucose BETWEEN 100 AND 139 OR BMI BETWEEN 30 AND 34.9 THEN 'Orta'
                    ELSE 'Düşük'
                  END
            ";

            return await _connection.QueryAsync<RiskSegmentation>(query, transaction: _transaction);
        }


        public async Task<IEnumerable<BmiDistribution>> GetBmiDistributionAsync()
        {
            string query = @"
                SELECT
                  CASE
                    WHEN BMI < 18.5 THEN 'Zayıf'
                    WHEN BMI >= 18.5 AND BMI < 24.9 THEN 'Sağlıklı'
                    WHEN BMI >= 25 AND BMI < 29.9 THEN 'Şişman'
                    WHEN BMI >= 30 AND BMI < 39.9 THEN 'Obez'
                    WHEN BMI >= 40 THEN 'Aşırı Obez'
                  END AS BMICategory,
                  COUNT(Id) AS Total
                FROM Diabetes
                GROUP BY
                  CASE
                    WHEN BMI < 18.5 THEN 'Zayıf'
                    WHEN BMI >= 18.5 AND BMI < 24.9 THEN 'Sağlıklı'
                    WHEN BMI >= 25 AND BMI < 29.9 THEN 'Şişman'
                    WHEN BMI >= 30 AND BMI < 39.9 THEN 'Obez'
                    WHEN BMI >= 40 THEN 'Aşırı Obez'
                  END"
            ;

            return await _connection.QueryAsync<BmiDistribution>(query);
        }


        public async Task<IEnumerable<AgeBloodPressure>> GetBloodPressureByAgeGroupAsync()
        {
            string query = @"
                SELECT
                  FLOOR(DATEDIFF(YEAR, DateOfBirth, GETDATE()) / 10) * 10 AS AgeStart,
                  FORMAT(AVG(CAST(BloodPressure AS FLOAT)), 'N2') AS AverageBloodPressure
                FROM Diabetes
                GROUP BY FLOOR(DATEDIFF(YEAR, DateOfBirth, GETDATE()) / 10)
                ORDER BY AgeStart;
            ";

            return await _connection.QueryAsync<AgeBloodPressure>(query, transaction: _transaction);
        }
    }
}