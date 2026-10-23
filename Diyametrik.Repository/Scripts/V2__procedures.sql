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

-- ==============================================================================
-- Method:      PatientRepository.CreateAsync
-- Description: Adds a patient; the first measurement is added after it.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_patient
    @p_id UNIQUEIDENTIFIER,
    @p_first_name NVARCHAR(50),
    @p_last_name NVARCHAR(50),
    @p_birth_date DATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO patients (id, first_name, last_name, birth_date)
    VALUES (@p_id, @p_first_name, @p_last_name, @p_birth_date);

    SELECT id, first_name, last_name, birth_date, created_at, updated_at
    FROM patients
    WHERE id = @p_id;
END;
GO

-- ==============================================================================
-- Method:      PatientRepository.UpdateAsync
-- Description: Changes the name and the birth date of a patient.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_patient
    @p_id UNIQUEIDENTIFIER,
    @p_first_name NVARCHAR(50),
    @p_last_name NVARCHAR(50),
    @p_birth_date DATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE patients
    SET
        first_name = @p_first_name,
        last_name = @p_last_name,
        birth_date = @p_birth_date,
        updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;

    SELECT id, first_name, last_name, birth_date, created_at, updated_at
    FROM patients
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      PatientRepository.DeleteAsync
-- Description: Removes a patient from every list and chart.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_patient
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE patients
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.GetAllByPatientIdAsync
-- Description: Returns the measurements of a patient, the oldest one first.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_measurements_by_patient_id
    @p_patient_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.id,
        m.patient_id,
        m.measured_on,
        a.age,
        m.pregnancies,
        m.glucose,
        m.blood_pressure,
        m.skin_thickness,
        m.insulin,
        m.bmi,
        m.pedigree,
        m.has_diabetes,
        m.risk_score,
        m.risk_level
    FROM measurements m
    JOIN patients p ON p.id = m.patient_id
    CROSS APPLY fn_get_age(p.birth_date, m.measured_on) a
    WHERE m.patient_id = @p_patient_id AND m.deleted_at IS NULL AND p.deleted_at IS NULL
    ORDER BY m.measured_on;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.CreateAsync
-- Description: Adds a measurement; trg_measurements_risk writes its risk.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_measurement
    @p_id UNIQUEIDENTIFIER,
    @p_patient_id UNIQUEIDENTIFIER,
    @p_measured_on DATE,
    @p_pregnancies TINYINT,
    @p_glucose SMALLINT,
    @p_blood_pressure SMALLINT,
    @p_skin_thickness SMALLINT,
    @p_insulin SMALLINT,
    @p_bmi DECIMAL(4, 1),
    @p_pedigree DECIMAL(5, 3),
    @p_has_diabetes BIT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO measurements (id, patient_id, measured_on, pregnancies, glucose, blood_pressure, skin_thickness, insulin, bmi, pedigree, has_diabetes)
    VALUES (@p_id, @p_patient_id, @p_measured_on, @p_pregnancies, @p_glucose, @p_blood_pressure, @p_skin_thickness, @p_insulin, @p_bmi, @p_pedigree, @p_has_diabetes);

    SELECT
        m.id,
        m.patient_id,
        m.measured_on,
        a.age,
        m.pregnancies,
        m.glucose,
        m.blood_pressure,
        m.skin_thickness,
        m.insulin,
        m.bmi,
        m.pedigree,
        m.has_diabetes,
        m.risk_score,
        m.risk_level
    FROM measurements m
    JOIN patients p ON p.id = m.patient_id
    CROSS APPLY fn_get_age(p.birth_date, m.measured_on) a
    WHERE m.id = @p_id;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.UpdateAsync
-- Description: Changes a measurement; trg_measurements_risk writes its risk.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_measurement
    @p_id UNIQUEIDENTIFIER,
    @p_measured_on DATE,
    @p_pregnancies TINYINT,
    @p_glucose SMALLINT,
    @p_blood_pressure SMALLINT,
    @p_skin_thickness SMALLINT,
    @p_insulin SMALLINT,
    @p_bmi DECIMAL(4, 1),
    @p_pedigree DECIMAL(5, 3),
    @p_has_diabetes BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE measurements
    SET
        measured_on = @p_measured_on,
        pregnancies = @p_pregnancies,
        glucose = @p_glucose,
        blood_pressure = @p_blood_pressure,
        skin_thickness = @p_skin_thickness,
        insulin = @p_insulin,
        bmi = @p_bmi,
        pedigree = @p_pedigree,
        has_diabetes = @p_has_diabetes,
        updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;

    SELECT
        m.id,
        m.patient_id,
        m.measured_on,
        a.age,
        m.pregnancies,
        m.glucose,
        m.blood_pressure,
        m.skin_thickness,
        m.insulin,
        m.bmi,
        m.pedigree,
        m.has_diabetes,
        m.risk_score,
        m.risk_level
    FROM measurements m
    JOIN patients p ON p.id = m.patient_id
    CROSS APPLY fn_get_age(p.birth_date, m.measured_on) a
    WHERE m.id = @p_id AND m.deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      MeasurementRepository.DeleteAsync
-- Description: Removes a measurement.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_measurement
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE measurements
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetAllAsync
-- Description: Returns one page of the managers, the super admin first.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_users
    @p_search NVARCHAR(100) = NULL,
    @p_sort NVARCHAR(30) = NULL,
    @p_direction NVARCHAR(4) = NULL,
    @p_offset INT = 0,
    @p_limit INT = 2147483647
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        role,
        first_name,
        last_name,
        email,
        password_hash,
        is_active,
        last_login_at,
        created_at,
        updated_at
    FROM users
    WHERE deleted_at IS NULL
        AND (@p_search IS NULL OR CHARINDEX(@p_search, first_name + N' ' + last_name) > 0 OR CHARINDEX(@p_search, email) > 0)
    ORDER BY
        CASE WHEN @p_sort = N'lastLoginAt' AND last_login_at IS NULL THEN 1 ELSE 0 END,
        CASE WHEN @p_sort = N'lastLoginAt' AND @p_direction = N'desc' THEN last_login_at END DESC,
        CASE WHEN @p_sort = N'lastLoginAt' THEN last_login_at END,
        CASE WHEN @p_sort = N'email' AND @p_direction = N'desc' THEN email END DESC,
        CASE WHEN @p_sort = N'email' THEN email END,
        CASE WHEN @p_sort = N'name' AND @p_direction = N'desc' THEN first_name END DESC,
        CASE WHEN @p_sort = N'name' AND @p_direction = N'desc' THEN last_name END DESC,
        CASE WHEN @p_sort IS NULL AND role = N'SuperAdmin' THEN 0 ELSE 1 END,
        first_name,
        last_name,
        id
    OFFSET @p_offset ROWS FETCH NEXT @p_limit ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetCountAsync
-- Description: Returns the number of managers that match the same search.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_user_count
    @p_search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*)
    FROM users
    WHERE deleted_at IS NULL
        AND (@p_search IS NULL OR CHARINDEX(@p_search, first_name + N' ' + last_name) > 0 OR CHARINDEX(@p_search, email) > 0);
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetByIdAsync
-- Description: Returns a manager by the id.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_user_by_id
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        role,
        first_name,
        last_name,
        email,
        password_hash,
        is_active,
        last_login_at,
        created_at,
        updated_at
    FROM users
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.GetByEmailAsync
-- Description: Returns a manager by the e-mail address.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_user_by_email
    @p_email NVARCHAR(254)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        role,
        first_name,
        last_name,
        email,
        password_hash,
        is_active,
        last_login_at,
        created_at,
        updated_at
    FROM users
    WHERE email = @p_email AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.CreateAsync
-- Description: Adds a manager.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_user
    @p_id UNIQUEIDENTIFIER,
    @p_role NVARCHAR(20),
    @p_first_name NVARCHAR(50),
    @p_last_name NVARCHAR(50),
    @p_email NVARCHAR(254),
    @p_password_hash NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO users (id, role, first_name, last_name, email, password_hash)
    OUTPUT
        inserted.id,
        inserted.role,
        inserted.first_name,
        inserted.last_name,
        inserted.email,
        inserted.password_hash,
        inserted.is_active,
        inserted.last_login_at,
        inserted.created_at,
        inserted.updated_at
    VALUES (@p_id, @p_role, @p_first_name, @p_last_name, @p_email, @p_password_hash);
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdatePasswordAsync
-- Description: Changes the password; updated_at ends the open sessions.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user_password
    @p_id UNIQUEIDENTIFIER,
    @p_password_hash NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET password_hash = @p_password_hash, updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;

    SELECT
        id,
        role,
        first_name,
        last_name,
        email,
        password_hash,
        is_active,
        last_login_at,
        created_at,
        updated_at
    FROM users
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.ActivateSuperAdminAsync
-- Description: Gives the super admin the first address and password, once.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_activate_super_admin
    @p_email NVARCHAR(254),
    @p_password_hash NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @id UNIQUEIDENTIFIER =
    (
        SELECT id
        FROM users WITH (UPDLOCK)
        WHERE role = N'SuperAdmin' AND password_hash IS NULL AND deleted_at IS NULL
    );

    UPDATE users
    SET email = @p_email, password_hash = @p_password_hash, updated_at = SYSUTCDATETIME()
    WHERE id = @id;

    SELECT
        id,
        role,
        first_name,
        last_name,
        email,
        password_hash,
        is_active,
        last_login_at,
        created_at,
        updated_at
    FROM users
    WHERE id = @id;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.UpdateLastLoginAsync
-- Description: Writes the time of a sign-in; updated_at must stay the same.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_user_last_login
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET last_login_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;

    SELECT
        id,
        role,
        first_name,
        last_name,
        email,
        password_hash,
        is_active,
        last_login_at,
        created_at,
        updated_at
    FROM users
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      UserRepository.DeleteAsync
-- Description: Removes a manager; the super admin is protected.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_user
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE users
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      VisitRepository.CreateAsync
-- Description: Records one opened page.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_visit
    @p_id UNIQUEIDENTIFIER,
    @p_visitor_hash NVARCHAR(64),
    @p_path NVARCHAR(200),
    @p_referrer_host NVARCHAR(100),
    @p_device NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO visits (id, visitor_hash, path, referrer_host, device)
    OUTPUT
        inserted.id,
        inserted.visitor_hash,
        inserted.path,
        inserted.referrer_host,
        inserted.device,
        inserted.created_at
    VALUES (@p_id, @p_visitor_hash, @p_path, @p_referrer_host, @p_device);
END;
GO

-- ==============================================================================
-- Method:      VisitRepository.GetSummaryAsync
-- Description: Returns the numbers of today next to those of yesterday.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_visit_summary
    @p_today_start DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @yesterday_start DATETIME2(3) = DATEADD(DAY, -1, @p_today_start);

    SELECT
        v.today_visitor_count,
        v.yesterday_visitor_count,
        v.today_visit_count,
        v.yesterday_visit_count,
        v.today_patient_visit_count,
        v.yesterday_patient_visit_count,
        q.today_question_count,
        q.yesterday_question_count
    FROM
    (
        SELECT
            COUNT(DISTINCT CASE WHEN created_at >= @p_today_start THEN visitor_hash END) AS today_visitor_count,
            COUNT(DISTINCT CASE WHEN created_at < @p_today_start THEN visitor_hash END) AS yesterday_visitor_count,
            COUNT(CASE WHEN created_at >= @p_today_start THEN 1 END) AS today_visit_count,
            COUNT(CASE WHEN created_at < @p_today_start THEN 1 END) AS yesterday_visit_count,
            COUNT(CASE WHEN created_at >= @p_today_start AND path LIKE N'/hastalar/%' THEN 1 END) AS today_patient_visit_count,
            COUNT(CASE WHEN created_at < @p_today_start AND path LIKE N'/hastalar/%' THEN 1 END) AS yesterday_patient_visit_count
        FROM visits
        WHERE created_at >= @yesterday_start AND deleted_at IS NULL
    ) v
    CROSS JOIN
    (
        SELECT
            COUNT(CASE WHEN created_at >= @p_today_start THEN 1 END) AS today_question_count,
            COUNT(CASE WHEN created_at < @p_today_start THEN 1 END) AS yesterday_question_count
        FROM chat_messages
        WHERE created_at >= @yesterday_start AND deleted_at IS NULL
    ) q;
END;
GO

-- ==============================================================================
-- Method:      VisitRepository.GetVisitorsByDayAsync
-- Description: Returns the visitors of each day, also of the empty days.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_visitors_by_day
    @p_first_day DATE,
    @p_start DATETIME2(3),
    @p_day_count INT
AS
BEGIN
    SET NOCOUNT ON;

    -- @p_start is the UTC time at which @p_first_day begins in Turkey.
    WITH days AS
    (
        SELECT 0 AS number
        UNION ALL
        SELECT number + 1 FROM days WHERE number + 1 < @p_day_count
    )
    SELECT
        DATEADD(DAY, d.number, @p_first_day) AS day,
        COUNT(DISTINCT v.visitor_hash) AS visitor_count,
        COUNT(v.id) AS visit_count
    FROM days d
    LEFT JOIN visits v ON v.created_at >= DATEADD(DAY, d.number, @p_start)
        AND v.created_at < DATEADD(DAY, d.number + 1, @p_start)
        AND v.deleted_at IS NULL
    GROUP BY d.number
    ORDER BY d.number;
END;
GO

-- ==============================================================================
-- Method:      VisitRepository.GetVisitsByPageAsync
-- Description: Returns the most opened pages; patient pages count as one.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_visits_by_page
    @p_start DATETIME2(3),
    @p_limit INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@p_limit)
        g.page,
        COUNT(*) AS visit_count
    FROM visits v
    CROSS APPLY
    (
        SELECT CASE WHEN v.path LIKE N'/hastalar/%' THEN N'/hastalar/{id}' ELSE v.path END AS page
    ) g
    WHERE v.created_at >= @p_start AND v.deleted_at IS NULL
    GROUP BY g.page
    ORDER BY visit_count DESC, g.page;
END;
GO

-- ==============================================================================
-- Method:      ChatMessageRepository.GetAllAsync
-- Description: Returns one page of the questions, the newest one first.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_chat_messages
    @p_search NVARCHAR(100) = NULL,
    @p_sort NVARCHAR(30) = NULL,
    @p_direction NVARCHAR(4) = NULL,
    @p_offset INT = 0,
    @p_limit INT = 2147483647
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        visitor_hash,
        conversation_id,
        question,
        answer,
        chart,
        status,
        created_at,
        updated_at
    FROM chat_messages
    WHERE deleted_at IS NULL
        AND (@p_search IS NULL OR CHARINDEX(@p_search, question) > 0)
    ORDER BY
        CASE WHEN @p_sort = N'question' AND @p_direction = N'desc' THEN question END DESC,
        CASE WHEN @p_sort = N'question' THEN question END,
        CASE WHEN @p_sort = N'createdAt' AND @p_direction = N'asc' THEN created_at END,
        created_at DESC,
        id
    OFFSET @p_offset ROWS FETCH NEXT @p_limit ROWS ONLY;
END;
GO

-- ==============================================================================
-- Method:      ChatMessageRepository.GetCountAsync
-- Description: Returns the number of questions that match the same search.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_chat_message_count
    @p_search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*)
    FROM chat_messages
    WHERE deleted_at IS NULL
        AND (@p_search IS NULL OR CHARINDEX(@p_search, question) > 0);
END;
GO

-- ==============================================================================
-- Method:      ChatMessageRepository.GetAllByConversationIdAsync
-- Description: Returns the last answered questions, the oldest one first.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_all_chat_messages_by_conversation_id
    @p_conversation_id UNIQUEIDENTIFIER,
    @p_visitor_hash NVARCHAR(64),
    @p_limit INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        visitor_hash,
        conversation_id,
        question,
        answer,
        chart,
        status,
        created_at,
        updated_at
    FROM
    (
        SELECT TOP (@p_limit)
            id,
            visitor_hash,
            conversation_id,
            question,
            answer,
            chart,
            status,
            created_at,
            updated_at
        FROM chat_messages
        WHERE conversation_id = @p_conversation_id
            AND visitor_hash = @p_visitor_hash
            AND status = N'Completed'
            AND deleted_at IS NULL
        ORDER BY created_at DESC
    ) m
    ORDER BY created_at;
END;
GO

-- ==============================================================================
-- Method:      ChatMessageRepository.GetByIdAsync
-- Description: Returns a question with its answer.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_chat_message_by_id
    @p_id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        visitor_hash,
        conversation_id,
        question,
        answer,
        chart,
        status,
        created_at,
        updated_at
    FROM chat_messages
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      ChatMessageRepository.CreateAsync
-- Description: Saves a question unless the visitor has used up the day.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_chat_message
    @p_id UNIQUEIDENTIFIER,
    @p_visitor_hash NVARCHAR(64),
    @p_conversation_id UNIQUEIDENTIFIER,
    @p_question NVARCHAR(500),
    @p_status NVARCHAR(20),
    @p_day_start DATETIME2(3),
    @p_daily_limit INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @question_count INT;

    SELECT @question_count = COUNT(*)
    FROM chat_messages WITH (UPDLOCK, HOLDLOCK)
    WHERE visitor_hash = @p_visitor_hash
        AND created_at >= @p_day_start
        AND deleted_at IS NULL
        AND (status = N'Completed' OR (status = N'Pending' AND created_at > DATEADD(MINUTE, -5, SYSUTCDATETIME())));

    IF @question_count >= @p_daily_limit
    BEGIN
        THROW 51000, N'usp_insert_chat_message_daily_limit', 1;
    END;

    INSERT INTO chat_messages (id, visitor_hash, conversation_id, question, status)
    OUTPUT
        inserted.id,
        inserted.visitor_hash,
        inserted.conversation_id,
        inserted.question,
        inserted.answer,
        inserted.chart,
        inserted.status,
        inserted.created_at,
        inserted.updated_at
    VALUES (@p_id, @p_visitor_hash, @p_conversation_id, @p_question, @p_status);
END;
GO

-- ==============================================================================
-- Method:      ChatMessageRepository.UpdateAsync
-- Description: Writes the answer of a question.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_update_chat_message
    @p_id UNIQUEIDENTIFIER,
    @p_answer NVARCHAR(MAX),
    @p_chart NVARCHAR(MAX),
    @p_status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE chat_messages
    SET
        answer = @p_answer,
        chart = @p_chart,
        status = @p_status,
        updated_at = SYSUTCDATETIME()
    OUTPUT
        inserted.id,
        inserted.visitor_hash,
        inserted.conversation_id,
        inserted.question,
        inserted.answer,
        inserted.chart,
        inserted.status,
        inserted.created_at,
        inserted.updated_at
    WHERE id = @p_id AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      ChartCommentRepository.GetAsync
-- Description: Returns the comment of a chart with the same filters.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_get_chart_comment
    @p_chart_type NVARCHAR(40),
    @p_filter_key NVARCHAR(400),
    @p_patient_id UNIQUEIDENTIFIER = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT id, patient_id, chart_type, filter_key, content, created_at, updated_at
    FROM chart_comments
    WHERE chart_type = @p_chart_type
        AND filter_key = @p_filter_key
        AND (patient_id = @p_patient_id OR (patient_id IS NULL AND @p_patient_id IS NULL))
        AND deleted_at IS NULL;
END;
GO

-- ==============================================================================
-- Method:      ChartCommentRepository.CreateAsync
-- Description: Saves the comment of a chart.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_insert_chart_comment
    @p_id UNIQUEIDENTIFIER,
    @p_patient_id UNIQUEIDENTIFIER,
    @p_chart_type NVARCHAR(40),
    @p_filter_key NVARCHAR(400),
    @p_content NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO chart_comments (id, patient_id, chart_type, filter_key, content)
    OUTPUT
        inserted.id,
        inserted.patient_id,
        inserted.chart_type,
        inserted.filter_key,
        inserted.content,
        inserted.created_at,
        inserted.updated_at
    VALUES (@p_id, @p_patient_id, @p_chart_type, @p_filter_key, @p_content);
END;
GO

-- ==============================================================================
-- Method:      ChartCommentRepository.DeleteAllAsync
-- Description: Removes every comment, because the data has changed.
-- ==============================================================================

CREATE OR ALTER PROCEDURE usp_delete_all_chart_comments
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE chart_comments
    SET deleted_at = SYSUTCDATETIME(), updated_at = SYSUTCDATETIME()
    WHERE deleted_at IS NULL;
END;
GO
