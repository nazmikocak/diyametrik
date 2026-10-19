SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Used by:     trg_measurements_risk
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
    RETURN 1 / (1 + EXP(-(-0.855
        + 1.082 * (COALESCE(@p_glucose, 121.656) - 121.656) / 30.418
        + 0.612 * (COALESCE(@p_bmi, 32.455) - 32.455) / 6.871
        + 0.131 * (COALESCE(@p_age, 33.241) - 33.241) / 11.753
        + 0.408 * (COALESCE(@p_pregnancies, 3.845) - 3.845) / 3.367
        + 0.286 * (COALESCE(@p_pedigree, 0.472) - 0.472) / 0.331)));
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
