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
        CAST(f.diabetic_count AS DECIMAL(9, 4)) / NULLIF(f.patient_count, 0) AS diabetic_share,
        f.average_risk,
        dbo.fn_get_risk_level(f.average_risk) AS average_risk_level,
        f.average_pregnancies,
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
            AVG(CAST(pregnancies AS DECIMAL(9, 4))) AS average_pregnancies,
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
        COUNT(f.patient_id) AS patient_count,
        CAST(COUNT(f.patient_id) AS DECIMAL(9, 4)) / NULLIF(SUM(COUNT(f.patient_id)) OVER (), 0) AS patient_share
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
        a.age_group,
        a.overall_average_glucose,
        f.average_glucose,
        COALESCE(f.patient_count, 0) AS patient_count
    FROM
    (
        SELECT
            age_range,
            age_group,
            AVG(CAST(glucose AS DECIMAL(9, 4))) AS overall_average_glucose
        FROM vw_patient_risks
        GROUP BY age_range, age_group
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

-- ==============================================================================
-- Method:      MeasurementRepository.GetGlucoseDistributionAsync
-- Description: Returns the number and the share of patients in each glucose range.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_glucose_distribution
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
        r.glucose_range,
        COUNT(f.patient_id) AS patient_count,
        CAST(COUNT(f.patient_id) AS DECIMAL(9, 4)) / NULLIF(SUM(COUNT(f.patient_id)) OVER (), 0) AS patient_share
    FROM (VALUES
        (0, 79, N'80 altı'),
        (80, 99, N'80-99'),
        (100, 119, N'100-119'),
        (120, 139, N'120-139'),
        (140, 159, N'140-159'),
        (160, 179, N'160-179'),
        (180, 1000, N'180+')) r (minimum, maximum, glucose_range)
    LEFT JOIN fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes) f ON f.glucose BETWEEN r.minimum AND r.maximum
    GROUP BY r.minimum, r.glucose_range
    ORDER BY r.minimum;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetFilterCountsAsync
-- Description: Returns the number of patients behind each filter option; the choices of the same filter are left out.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_filter_counts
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
        N'AgeGroups' AS filter_name,
        age_group AS filter_value,
        COUNT(*) AS patient_count
    FROM fn_get_filtered_measurements(NULL, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
    WHERE age_group IS NOT NULL
    GROUP BY age_group
    UNION ALL
    SELECT
        N'BmiGroups' AS filter_name,
        bmi_group AS filter_value,
        COUNT(*) AS patient_count
    FROM fn_get_filtered_measurements(@p_age_groups, NULL, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
    WHERE bmi_group IS NOT NULL
    GROUP BY bmi_group
    UNION ALL
    SELECT
        N'GlucoseGroups' AS filter_name,
        glucose_group AS filter_value,
        COUNT(*) AS patient_count
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, NULL, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
    WHERE glucose_group IS NOT NULL
    GROUP BY glucose_group
    UNION ALL
    SELECT
        N'PregnancyGroups' AS filter_name,
        pregnancy_group AS filter_value,
        COUNT(*) AS patient_count
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, NULL, @p_risk_levels, @p_has_diabetes)
    WHERE pregnancy_group IS NOT NULL
    GROUP BY pregnancy_group
    UNION ALL
    SELECT
        N'RiskLevels' AS filter_name,
        risk_level AS filter_value,
        COUNT(*) AS patient_count
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, NULL, @p_has_diabetes)
    WHERE risk_level IS NOT NULL
    GROUP BY risk_level
    UNION ALL
    SELECT
        N'HasDiabetes' AS filter_name,
        CASE WHEN has_diabetes = 1 THEN N'true' ELSE N'false' END AS filter_value,
        COUNT(*) AS patient_count
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, NULL)
    WHERE has_diabetes IS NOT NULL
    GROUP BY has_diabetes;
END;
GO
