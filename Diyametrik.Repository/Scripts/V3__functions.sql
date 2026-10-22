SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Used by:     trg_measurements_risk, measurement procedures
-- Description: Returns the age of a person on a day.
-- ==============================================================================

CREATE OR ALTER FUNCTION fn_get_age
(
    @p_birth_date DATE,
    @p_day DATE
)
RETURNS TABLE
AS
RETURN
(
    SELECT DATEDIFF(YEAR, @p_birth_date, @p_day)
        - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @p_birth_date, @p_day), @p_birth_date) > @p_day THEN 1 ELSE 0 END AS age
);
GO

-- ==============================================================================
-- Used by:     fn_get_risk_score, usp_get_all_similar_patients, usp_get_risk_simulation
-- Description: Returns how far each value is from the mean and its effect.
-- ==============================================================================

CREATE OR ALTER FUNCTION fn_get_risk_effects
(
    @p_glucose FLOAT,
    @p_bmi FLOAT,
    @p_age FLOAT,
    @p_pregnancies FLOAT,
    @p_pedigree FLOAT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        v.glucose,
        v.bmi,
        d.glucose_deviation,
        d.bmi_deviation,
        d.age_deviation,
        d.pregnancies_deviation,
        d.pedigree_deviation,
        1.082 * d.glucose_deviation AS glucose_effect,
        0.612 * d.bmi_deviation AS bmi_effect,
        0.131 * d.age_deviation AS age_effect,
        0.408 * d.pregnancies_deviation AS pregnancies_effect,
        0.286 * d.pedigree_deviation AS pedigree_effect
    FROM
    (
        SELECT
            COALESCE(@p_glucose, 121.656) AS glucose,
            COALESCE(@p_bmi, 32.455) AS bmi
    ) v
    CROSS APPLY
    (
        SELECT
            (v.glucose - 121.656) / 30.418 AS glucose_deviation,
            (v.bmi - 32.455) / 6.871 AS bmi_deviation,
            (COALESCE(@p_age, 33.241) - 33.241) / 11.753 AS age_deviation,
            (COALESCE(@p_pregnancies, 3.845) - 3.845) / 3.367 AS pregnancies_deviation,
            (COALESCE(@p_pedigree, 0.472) - 0.472) / 0.331 AS pedigree_deviation
    ) d
);
GO

-- ==============================================================================
-- Used by:     trg_measurements_risk, usp_get_risk_simulation
-- Description: Returns the diabetes risk between 0 and 1.
-- ==============================================================================

CREATE OR ALTER FUNCTION fn_get_risk_score
(
    @p_glucose FLOAT,
    @p_bmi FLOAT,
    @p_age FLOAT,
    @p_pregnancies FLOAT,
    @p_pedigree FLOAT
)
RETURNS DECIMAL(5, 4)
AS
BEGIN
    RETURN
    (
        SELECT 1 / (1 + EXP(-(-0.855 + glucose_effect + bmi_effect + age_effect + pregnancies_effect + pedigree_effect)))
        FROM fn_get_risk_effects(@p_glucose, @p_bmi, @p_age, @p_pregnancies, @p_pedigree)
    );
END;
GO

-- ==============================================================================
-- Used by:     trg_measurements_risk
-- Description: Returns the risk group of a risk score.
-- ==============================================================================

CREATE OR ALTER FUNCTION fn_get_risk_level
(
    @p_risk_score DECIMAL(5, 4)
)
RETURNS NVARCHAR(10)
AS
BEGIN
    RETURN CASE
        WHEN @p_risk_score < 0.2 THEN N'Low'
        WHEN @p_risk_score < 0.5 THEN N'Medium'
        ELSE N'High'
    END;
END;
GO

-- ==============================================================================
-- Used by:     All chart and patient list procedures
-- Description: Returns the patients that match the filters of the visitor.
-- ==============================================================================

CREATE OR ALTER FUNCTION fn_get_filtered_measurements
(
    @p_age_groups NVARCHAR(200),
    @p_bmi_groups NVARCHAR(200),
    @p_glucose_groups NVARCHAR(200),
    @p_pregnancy_groups NVARCHAR(200),
    @p_risk_levels NVARCHAR(200),
    @p_has_diabetes BIT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        patient_id,
        first_name,
        last_name,
        birth_date,
        measurement_id,
        measured_on,
        age,
        age_group,
        age_range,
        pregnancies,
        glucose,
        blood_pressure,
        skin_thickness,
        insulin,
        bmi,
        pedigree,
        has_diabetes,
        risk_score,
        risk_level,
        pregnancy_group,
        glucose_group,
        bmi_group
    FROM vw_patient_risks
    WHERE (@p_has_diabetes IS NULL OR has_diabetes = @p_has_diabetes)
        AND (@p_age_groups IS NULL OR age_group IN (SELECT value FROM STRING_SPLIT(@p_age_groups, N',')))
        AND (@p_bmi_groups IS NULL OR bmi_group IN (SELECT value FROM STRING_SPLIT(@p_bmi_groups, N',')))
        AND (@p_glucose_groups IS NULL OR glucose_group IN (SELECT value FROM STRING_SPLIT(@p_glucose_groups, N',')))
        AND (@p_pregnancy_groups IS NULL OR pregnancy_group IN (SELECT value FROM STRING_SPLIT(@p_pregnancy_groups, N',')))
        AND (@p_risk_levels IS NULL OR risk_level IN (SELECT value FROM STRING_SPLIT(@p_risk_levels, N',')))
);
GO
