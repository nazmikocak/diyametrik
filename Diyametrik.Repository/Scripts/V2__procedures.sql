SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetSummaryAsync
-- Description: Returns the panel averages next to those of all patients.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_measurement_summary
    @p_age_groups NVARCHAR(200) = NULL,
    @p_bmi_groups NVARCHAR(200) = NULL,
    @p_glucose_groups NVARCHAR(200) = NULL,
    @p_pregnancy_groups NVARCHAR(200) = NULL,
    @p_risk_levels NVARCHAR(200) = NULL,
    @p_has_diabetes BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        f.patient_count,
        f.diabetic_count,
        f.average_risk,
        f.average_glucose,
        a.overall_average_glucose,
        a.diabetic_average_glucose,
        f.average_bmi,
        a.overall_average_bmi,
        a.diabetic_average_bmi,
        f.average_blood_pressure,
        a.overall_average_blood_pressure,
        a.diabetic_average_blood_pressure
    FROM
    (
        SELECT
            COUNT(*) AS patient_count,
            COUNT(CASE WHEN has_diabetes = 1 THEN 1 END) AS diabetic_count,
            AVG(risk_score) AS average_risk,
            AVG(CAST(glucose AS DECIMAL(9, 4))) AS average_glucose,
            AVG(CAST(bmi AS DECIMAL(9, 4))) AS average_bmi,
            AVG(CAST(blood_pressure AS DECIMAL(9, 4))) AS average_blood_pressure
        FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
    ) f
    CROSS JOIN
    (
        SELECT
            AVG(CAST(glucose AS DECIMAL(9, 4))) AS overall_average_glucose,
            AVG(CASE WHEN has_diabetes = 1 THEN CAST(glucose AS DECIMAL(9, 4)) END) AS diabetic_average_glucose,
            AVG(CAST(bmi AS DECIMAL(9, 4))) AS overall_average_bmi,
            AVG(CASE WHEN has_diabetes = 1 THEN CAST(bmi AS DECIMAL(9, 4)) END) AS diabetic_average_bmi,
            AVG(CAST(blood_pressure AS DECIMAL(9, 4))) AS overall_average_blood_pressure,
            AVG(CASE WHEN has_diabetes = 1 THEN CAST(blood_pressure AS DECIMAL(9, 4)) END) AS diabetic_average_blood_pressure
        FROM vw_patient_risks
    ) a;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetRiskDistributionAsync
-- Description: Returns the number of patients in each risk group.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_risk_distribution
    @p_age_groups NVARCHAR(200) = NULL,
    @p_bmi_groups NVARCHAR(200) = NULL,
    @p_glucose_groups NVARCHAR(200) = NULL,
    @p_pregnancy_groups NVARCHAR(200) = NULL,
    @p_risk_levels NVARCHAR(200) = NULL,
    @p_has_diabetes BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        l.risk_level,
        COUNT(f.patient_id) AS patient_count
    FROM (VALUES (1, N'Low'), (2, N'Medium'), (3, N'High')) l (sort_order, risk_level)
    LEFT JOIN fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes) f ON f.risk_level = l.risk_level
    GROUP BY l.sort_order, l.risk_level
    ORDER BY l.sort_order;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetGlucoseByAgeAsync
-- Description: Returns the average glucose of each age range.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_glucose_by_age
    @p_age_groups NVARCHAR(200) = NULL,
    @p_bmi_groups NVARCHAR(200) = NULL,
    @p_glucose_groups NVARCHAR(200) = NULL,
    @p_pregnancy_groups NVARCHAR(200) = NULL,
    @p_risk_levels NVARCHAR(200) = NULL,
    @p_has_diabetes BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.age_range,
        a.overall_average_glucose,
        f.average_glucose,
        COALESCE(f.patient_count, 0) AS patient_count
    FROM
    (
        SELECT
            age_range,
            AVG(CAST(glucose AS DECIMAL(9, 4))) AS overall_average_glucose
        FROM vw_patient_risks
        GROUP BY age_range
    ) a
    LEFT JOIN
    (
        SELECT
            age_range,
            AVG(CAST(glucose AS DECIMAL(9, 4))) AS average_glucose,
            COUNT(glucose) AS patient_count
        FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
        GROUP BY age_range
    ) f ON f.age_range = a.age_range
    ORDER BY a.age_range;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetGlucoseBmiPointsAsync
-- Description: Returns the glucose and body mass index of each patient.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_glucose_bmi_points
    @p_age_groups NVARCHAR(200) = NULL,
    @p_bmi_groups NVARCHAR(200) = NULL,
    @p_glucose_groups NVARCHAR(200) = NULL,
    @p_pregnancy_groups NVARCHAR(200) = NULL,
    @p_risk_levels NVARCHAR(200) = NULL,
    @p_has_diabetes BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        patient_id,
        glucose,
        bmi,
        risk_level
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
    WHERE glucose IS NOT NULL AND bmi IS NOT NULL
    ORDER BY glucose, bmi;
END;
GO
