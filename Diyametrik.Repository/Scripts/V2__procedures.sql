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
        first_name,
        last_name,
        age,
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

-- ==============================================================================
-- Method:      MeasurementRepository.GetRiskSimulationAsync
-- Description: Returns the risk of a patient with some values changed.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_risk_simulation
    @p_patient_id UNIQUEIDENTIFIER,
    @p_glucose SMALLINT = NULL,
    @p_bmi DECIMAL(4, 1) = NULL,
    @p_age TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(e.glucose AS DECIMAL(9, 4)) AS glucose,
        CAST(e.bmi AS DECIMAL(9, 4)) AS bmi,
        v.age,
        s.risk_score,
        dbo.fn_get_risk_level(s.risk_score) AS risk_level,
        CAST(e.glucose_effect AS DECIMAL(9, 4)) AS glucose_effect,
        CAST(e.bmi_effect AS DECIMAL(9, 4)) AS bmi_effect,
        CAST(e.age_effect AS DECIMAL(9, 4)) AS age_effect,
        CAST(e.pregnancies_effect AS DECIMAL(9, 4)) AS pregnancies_effect,
        CAST(e.pedigree_effect AS DECIMAL(9, 4)) AS pedigree_effect
    FROM vw_patient_risks p
    CROSS APPLY
    (
        SELECT
            COALESCE(@p_glucose, p.glucose) AS glucose,
            COALESCE(@p_bmi, p.bmi) AS bmi,
            COALESCE(@p_age, p.age) AS age
    ) v
    CROSS APPLY fn_get_risk_effects(v.glucose, v.bmi, v.age, p.pregnancies, p.pedigree) e
    CROSS APPLY (SELECT dbo.fn_get_risk_score(v.glucose, v.bmi, v.age, p.pregnancies, p.pedigree) AS risk_score) s
    WHERE p.patient_id = @p_patient_id;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetAgeGroupValuesAsync
-- Description: Returns the values of the age group of a patient.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_age_group_values
    @p_patient_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.measurement_type,
        m.measurement_value,
        COUNT(*) AS patient_count,
        COALESCE(CAST(SUM(COUNT(*)) OVER (PARTITION BY m.measurement_type ORDER BY m.measurement_value ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING) AS DECIMAL(9, 4)), 0)
            / SUM(COUNT(*)) OVER (PARTITION BY m.measurement_type) AS lower_share,
        CAST(MAX(CASE WHEN g.patient_id = p.patient_id THEN 1 ELSE 0 END) AS BIT) AS is_patient
    FROM vw_patient_risks p
    JOIN vw_patient_risks g ON g.age_group = p.age_group
    CROSS APPLY (VALUES
        (N'Glucose', CAST(g.glucose AS DECIMAL(9, 1))),
        (N'Bmi', CAST(g.bmi AS DECIMAL(9, 1))),
        (N'BloodPressure', CAST(g.blood_pressure AS DECIMAL(9, 1)))) m (measurement_type, measurement_value)
    WHERE p.patient_id = @p_patient_id AND m.measurement_value IS NOT NULL
    GROUP BY m.measurement_type, m.measurement_value
    ORDER BY m.measurement_type, m.measurement_value;
END;
GO

-- ==============================================================================
-- Method:      PatientRepository.GetAllAsync
-- Description: Returns one page of the patients with their latest measurements.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_patients
    @p_age_groups NVARCHAR(200) = NULL,
    @p_bmi_groups NVARCHAR(200) = NULL,
    @p_glucose_groups NVARCHAR(200) = NULL,
    @p_pregnancy_groups NVARCHAR(200) = NULL,
    @p_risk_levels NVARCHAR(200) = NULL,
    @p_has_diabetes BIT = NULL,
    @p_search NVARCHAR(100) = NULL,
    @p_sort NVARCHAR(30) = NULL,
    @p_direction NVARCHAR(4) = NULL,
    @p_offset INT = 0,
    @p_limit INT = 2147483647
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        f.patient_id AS id,
        f.first_name,
        f.last_name,
        f.birth_date,
        f.measurement_id AS id,
        f.patient_id,
        f.measured_on,
        f.age,
        f.pregnancies,
        f.glucose,
        f.blood_pressure,
        f.skin_thickness,
        f.insulin,
        f.bmi,
        f.pedigree,
        f.has_diabetes,
        f.risk_score,
        f.risk_level
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes) f
    CROSS APPLY
    (
        SELECT CASE @p_sort
            WHEN N'age' THEN CAST(f.age AS DECIMAL(9, 4))
            WHEN N'glucose' THEN f.glucose
            WHEN N'bmi' THEN f.bmi
            WHEN N'bloodPressure' THEN f.blood_pressure
            WHEN N'riskScore' THEN f.risk_score
            WHEN N'hasDiabetes' THEN f.has_diabetes
        END AS sort_value
    ) s
    WHERE @p_search IS NULL OR CHARINDEX(@p_search, f.first_name + N' ' + f.last_name) > 0
    ORDER BY
        CASE WHEN s.sort_value IS NULL THEN 1 ELSE 0 END,
        CASE WHEN @p_direction = N'desc' THEN s.sort_value END DESC,
        s.sort_value,
        CASE WHEN @p_direction = N'desc' AND @p_sort = N'name' THEN f.first_name END DESC,
        CASE WHEN @p_direction = N'desc' AND @p_sort = N'name' THEN f.last_name END DESC,
        f.first_name,
        f.last_name,
        f.patient_id
    OFFSET @p_offset ROWS FETCH NEXT @p_limit ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      PatientRepository.GetCountAsync
-- Description: Returns the number of patients that match the same filters.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_patient_count
    @p_age_groups NVARCHAR(200) = NULL,
    @p_bmi_groups NVARCHAR(200) = NULL,
    @p_glucose_groups NVARCHAR(200) = NULL,
    @p_pregnancy_groups NVARCHAR(200) = NULL,
    @p_risk_levels NVARCHAR(200) = NULL,
    @p_has_diabetes BIT = NULL,
    @p_search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*)
    FROM fn_get_filtered_measurements(@p_age_groups, @p_bmi_groups, @p_glucose_groups, @p_pregnancy_groups, @p_risk_levels, @p_has_diabetes)
    WHERE @p_search IS NULL OR CHARINDEX(@p_search, first_name + N' ' + last_name) > 0;
END;
GO

-- ==============================================================================
-- Method:      PatientRepository.GetByIdAsync
-- Description: Returns a patient with the latest measurement.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_patient_by_id
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        patient_id AS id,
        first_name,
        last_name,
        birth_date,
        measurement_id AS id,
        patient_id,
        measured_on,
        age,
        pregnancies,
        glucose,
        blood_pressure,
        skin_thickness,
        insulin,
        bmi,
        pedigree,
        has_diabetes,
        risk_score,
        risk_level
    FROM vw_patient_risks
    WHERE patient_id = @p_id;
END;
GO

-- ==============================================================================
-- Method:      PatientRepository.GetAllSimilarAsync
-- Description: Returns the patients whose risk values are the closest.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_similar_patients
    @p_id UNIQUEIDENTIFIER,
    @p_limit INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@p_limit)
        o.patient_id AS id,
        o.first_name,
        o.last_name,
        o.birth_date,
        o.measurement_id AS id,
        o.patient_id,
        o.measured_on,
        o.age,
        o.pregnancies,
        o.glucose,
        o.blood_pressure,
        o.skin_thickness,
        o.insulin,
        o.bmi,
        o.pedigree,
        o.has_diabetes,
        o.risk_score,
        o.risk_level
    FROM vw_patient_risks p
    CROSS APPLY fn_get_risk_effects(p.glucose, p.bmi, p.age, p.pregnancies, p.pedigree) a
    JOIN vw_patient_risks o ON o.patient_id <> p.patient_id
    CROSS APPLY fn_get_risk_effects(o.glucose, o.bmi, o.age, o.pregnancies, o.pedigree) b
    WHERE p.patient_id = @p_id
    ORDER BY
        SQUARE(a.glucose_deviation - b.glucose_deviation)
        + SQUARE(a.bmi_deviation - b.bmi_deviation)
        + SQUARE(a.age_deviation - b.age_deviation)
        + SQUARE(a.pregnancies_deviation - b.pregnancies_deviation)
        + SQUARE(a.pedigree_deviation - b.pedigree_deviation),
        o.patient_id;
END;
GO
