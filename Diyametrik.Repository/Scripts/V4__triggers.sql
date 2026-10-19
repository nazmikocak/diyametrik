SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- Trigger:     trg_measurements_risk
-- Updates:     measurements.risk_score, measurements.risk_level
-- Description: Recalculates the risk when a measurement is written.
-- ==============================================================================

CREATE OR ALTER TRIGGER trg_measurements_risk ON measurements
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE m
    SET
        risk_score = s.risk_score,
        risk_level = dbo.fn_get_risk_level(s.risk_score)
    FROM measurements m
    INNER JOIN inserted i ON i.id = m.id
    INNER JOIN patients p ON p.id = m.patient_id
    CROSS APPLY
    (
        SELECT DATEDIFF(YEAR, p.birth_date, m.measured_on)
            - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.birth_date, m.measured_on), p.birth_date) > m.measured_on THEN 1 ELSE 0 END AS age
    ) a
    CROSS APPLY
    (
        SELECT dbo.fn_get_risk_score(m.glucose, m.bmi, a.age, m.pregnancies, m.pedigree) AS risk_score
    ) s;
END;
GO

-- ==============================================================================
-- Trigger:     trg_patients_risk
-- Updates:     measurements.updated_at
-- Description: Runs trg_measurements_risk when the birth date changes.
-- ==============================================================================

CREATE OR ALTER TRIGGER trg_patients_risk ON patients
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(birth_date)
    BEGIN
        UPDATE m
        SET updated_at = SYSUTCDATETIME()
        FROM measurements m
        INNER JOIN inserted i ON i.id = m.patient_id
        INNER JOIN deleted d ON d.id = i.id
        WHERE i.birth_date <> d.birth_date;
    END;
END;
GO

-- ==============================================================================
-- Trigger:     trg_users_protect_super_admin
-- Updates:     Nothing
-- Description: Rejects removing, disabling or demoting the super admin.
-- ==============================================================================

CREATE OR ALTER TRIGGER trg_users_protect_super_admin ON users
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM deleted d
        LEFT JOIN inserted i ON i.id = d.id
        WHERE d.role = N'SuperAdmin'
            AND d.deleted_at IS NULL
            AND (i.id IS NULL OR i.role <> N'SuperAdmin' OR i.deleted_at IS NOT NULL OR i.is_active = 0)
    )
    BEGIN
        THROW 51000, N'trg_users_protect_super_admin', 1;
    END;
END;
GO
