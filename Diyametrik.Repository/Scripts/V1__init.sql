SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE SCHEMA ai;
GO

-- ==============================================================================
-- Table:       users
-- Description: Stores the managers of the site.
-- ==============================================================================

CREATE TABLE users
(
    id UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_users_id DEFAULT NEWSEQUENTIALID(),
    role NVARCHAR(20) NOT NULL,
    first_name NVARCHAR(50) NOT NULL,
    last_name NVARCHAR(50) NOT NULL,
    email NVARCHAR(254) NOT NULL,
    password_hash NVARCHAR(100) NULL,
    is_active BIT NOT NULL CONSTRAINT df_users_is_active DEFAULT 1,
    last_login_at DATETIME2(3) NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_users_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,
    CONSTRAINT pk_users PRIMARY KEY (id),
    CONSTRAINT chk_users_role CHECK (role IN (N'SuperAdmin', N'Admin'))
);
GO

-- ==============================================================================
-- Index:       uq_users_email
-- Description: An e-mail address belongs to one account.
-- ==============================================================================

CREATE UNIQUE INDEX uq_users_email ON users (email) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       uq_users_role
-- Description: There is only one super admin.
-- ==============================================================================

CREATE UNIQUE INDEX uq_users_role ON users (role) WHERE role = N'SuperAdmin' AND deleted_at IS NULL;
GO

-- ==============================================================================
-- Table:       patients
-- Description: Stores the patients with fictional names and birth dates.
-- ==============================================================================

CREATE TABLE patients
(
    id UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_patients_id DEFAULT NEWSEQUENTIALID(),
    first_name NVARCHAR(50) NOT NULL,
    last_name NVARCHAR(50) NOT NULL,
    birth_date DATE NOT NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_patients_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,
    CONSTRAINT pk_patients PRIMARY KEY (id)
);
GO

-- ==============================================================================
-- Index:       ix_patients_last_name_first_name
-- Description: Speeds up searching and sorting by name.
-- ==============================================================================

CREATE INDEX ix_patients_last_name_first_name ON patients (last_name, first_name) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Table:       measurements
-- Description: Stores the measurements; a missing value is NULL, never 0.
-- ==============================================================================

CREATE TABLE measurements
(
    id UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_measurements_id DEFAULT NEWSEQUENTIALID(),
    patient_id UNIQUEIDENTIFIER NOT NULL,
    measured_on DATE NOT NULL,
    pregnancies TINYINT NOT NULL,
    glucose SMALLINT NULL,
    blood_pressure SMALLINT NULL,
    skin_thickness SMALLINT NULL,
    insulin SMALLINT NULL,
    bmi DECIMAL(4, 1) NULL,
    pedigree DECIMAL(5, 3) NOT NULL,
    has_diabetes BIT NOT NULL,
    risk_score DECIMAL(5, 4) NULL,
    risk_level NVARCHAR(10) NULL,
    pregnancy_group AS CASE
        WHEN pregnancies < 1 THEN N'None'
        WHEN pregnancies < 4 THEN N'From1To3'
        WHEN pregnancies < 8 THEN N'From4To7'
        ELSE N'From8'
    END PERSISTED,
    glucose_group AS CASE
        WHEN glucose IS NULL THEN NULL
        WHEN glucose < 100 THEN N'Under100'
        WHEN glucose < 140 THEN N'From100To139'
        WHEN glucose < 170 THEN N'From140To169'
        ELSE N'From170'
    END PERSISTED,
    bmi_group AS CASE
        WHEN bmi IS NULL THEN NULL
        WHEN bmi < 25 THEN N'Under25'
        WHEN bmi < 30 THEN N'From25To30'
        WHEN bmi < 35 THEN N'From30To35'
        WHEN bmi < 40 THEN N'From35To40'
        ELSE N'From40'
    END PERSISTED,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_measurements_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,
    CONSTRAINT pk_measurements PRIMARY KEY (id),
    CONSTRAINT fk_measurements_patient FOREIGN KEY (patient_id) REFERENCES patients (id),
    CONSTRAINT chk_measurements_pregnancies CHECK (pregnancies BETWEEN 0 AND 20),
    CONSTRAINT chk_measurements_glucose CHECK (glucose BETWEEN 40 AND 600),
    CONSTRAINT chk_measurements_blood_pressure CHECK (blood_pressure BETWEEN 20 AND 200),
    CONSTRAINT chk_measurements_skin_thickness CHECK (skin_thickness BETWEEN 5 AND 100),
    CONSTRAINT chk_measurements_insulin CHECK (insulin BETWEEN 1 AND 1000),
    CONSTRAINT chk_measurements_bmi CHECK (bmi BETWEEN 10 AND 80),
    CONSTRAINT chk_measurements_pedigree CHECK (pedigree BETWEEN 0.05 AND 3),
    CONSTRAINT chk_measurements_risk_score CHECK (risk_score BETWEEN 0 AND 1),
    CONSTRAINT chk_measurements_risk_level CHECK (risk_level IN (N'Low', N'Medium', N'High'))
);
GO

-- ==============================================================================
-- Index:       uq_measurements_patient_id_measured_on
-- Description: A patient has one measurement a day.
-- ==============================================================================

CREATE UNIQUE INDEX uq_measurements_patient_id_measured_on ON measurements (patient_id, measured_on DESC) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Table:       chat_messages
-- Description: Stores the questions of visitors and the answers of the agent.
-- ==============================================================================

CREATE TABLE chat_messages
(
    id UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_chat_messages_id DEFAULT NEWSEQUENTIALID(),
    visitor_hash NVARCHAR(64) NOT NULL,
    conversation_id UNIQUEIDENTIFIER NOT NULL,
    question NVARCHAR(500) NOT NULL,
    answer NVARCHAR(MAX) NULL,
    chart NVARCHAR(MAX) NULL,
    status NVARCHAR(20) NOT NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_chat_messages_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,
    CONSTRAINT pk_chat_messages PRIMARY KEY (id),
    CONSTRAINT chk_chat_messages_status CHECK (status IN (N'Pending', N'Completed', N'Failed')),
    CONSTRAINT chk_chat_messages_chart CHECK (ISJSON(chart) = 1)
);
GO

-- ==============================================================================
-- Index:       ix_chat_messages_visitor_hash_created_at
-- Description: Speeds up counting the questions a visitor asked today.
-- ==============================================================================

CREATE INDEX ix_chat_messages_visitor_hash_created_at ON chat_messages (visitor_hash, created_at) INCLUDE (status) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_chat_messages_conversation_id
-- Description: Speeds up reading a conversation.
-- ==============================================================================

CREATE INDEX ix_chat_messages_conversation_id ON chat_messages (conversation_id, created_at) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Index:       ix_chat_messages_created_at
-- Description: Speeds up listing the newest questions.
-- ==============================================================================

CREATE INDEX ix_chat_messages_created_at ON chat_messages (created_at DESC) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Table:       chart_comments
-- Description: Stores the comments the agent wrote for a chart.
-- ==============================================================================

CREATE TABLE chart_comments
(
    id UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_chart_comments_id DEFAULT NEWSEQUENTIALID(),
    patient_id UNIQUEIDENTIFIER NULL,
    chart_type NVARCHAR(40) NOT NULL,
    filter_key NVARCHAR(400) NOT NULL,
    content NVARCHAR(MAX) NOT NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_chart_comments_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,
    CONSTRAINT pk_chart_comments PRIMARY KEY (id),
    CONSTRAINT fk_chart_comments_patient FOREIGN KEY (patient_id) REFERENCES patients (id)
);
GO

-- ==============================================================================
-- Index:       uq_chart_comments_chart_type_filter_key_patient_id
-- Description: The same chart and filter has one comment.
-- ==============================================================================

CREATE UNIQUE INDEX uq_chart_comments_chart_type_filter_key_patient_id ON chart_comments (chart_type, filter_key, patient_id) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- Table:       visits
-- Description: Stores the page visits with a daily anonymous visitor hash.
-- ==============================================================================

CREATE TABLE visits
(
    id UNIQUEIDENTIFIER NOT NULL CONSTRAINT df_visits_id DEFAULT NEWSEQUENTIALID(),
    visitor_hash NVARCHAR(64) NOT NULL,
    path NVARCHAR(200) NOT NULL,
    referrer_host NVARCHAR(100) NULL,
    device NVARCHAR(10) NOT NULL,
    created_at DATETIME2(3) NOT NULL CONSTRAINT df_visits_created_at DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2(3) NULL,
    deleted_at DATETIME2(3) NULL,
    CONSTRAINT pk_visits PRIMARY KEY (id),
    CONSTRAINT chk_visits_device CHECK (device IN (N'Desktop', N'Mobile', N'Tablet'))
);
GO

-- ==============================================================================
-- Index:       ix_visits_created_at
-- Description: Speeds up the visit charts of a date range.
-- ==============================================================================

CREATE INDEX ix_visits_created_at ON visits (created_at) INCLUDE (visitor_hash, path, device) WHERE deleted_at IS NULL;
GO

-- ==============================================================================
-- View:        vw_patient_risks
-- Description: Joins each patient with the latest measurement and its groups.
-- ==============================================================================

CREATE VIEW vw_patient_risks
AS
SELECT
    p.id AS patient_id,
    p.first_name,
    p.last_name,
    p.birth_date,
    m.id AS measurement_id,
    m.measured_on,
    a.age,
    CASE
        WHEN a.age <= 30 THEN N'From21To30'
        WHEN a.age <= 40 THEN N'From31To40'
        WHEN a.age <= 50 THEN N'From41To50'
        WHEN a.age <= 60 THEN N'From51To60'
        ELSE N'From61'
    END AS age_group,
    CASE
        WHEN a.age <= 25 THEN N'21-25'
        WHEN a.age <= 30 THEN N'26-30'
        WHEN a.age <= 35 THEN N'31-35'
        WHEN a.age <= 40 THEN N'36-40'
        WHEN a.age <= 45 THEN N'41-45'
        WHEN a.age <= 50 THEN N'46-50'
        WHEN a.age <= 55 THEN N'51-55'
        WHEN a.age <= 60 THEN N'56-60'
        ELSE N'61+'
    END AS age_range,
    m.pregnancies,
    m.glucose,
    m.blood_pressure,
    m.skin_thickness,
    m.insulin,
    m.bmi,
    m.pedigree,
    m.has_diabetes,
    m.risk_score,
    m.risk_level,
    m.pregnancy_group,
    m.glucose_group,
    m.bmi_group
FROM patients p
CROSS APPLY
(
    SELECT TOP (1)
        id,
        measured_on,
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
    FROM measurements
    WHERE patient_id = p.id AND deleted_at IS NULL
    ORDER BY measured_on DESC
) m
CROSS APPLY
(
    SELECT DATEDIFF(YEAR, p.birth_date, m.measured_on)
        - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.birth_date, m.measured_on), p.birth_date) > m.measured_on THEN 1 ELSE 0 END AS age
) a
WHERE p.deleted_at IS NULL;
GO

-- ==============================================================================
-- View:        ai.patients
-- Description: Gives the agent the patients without names and keys.
-- ==============================================================================

CREATE VIEW ai.patients
AS
SELECT
    age,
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
    risk_level
FROM dbo.vw_patient_risks;
GO

-- ==============================================================================
-- User:        ai_reader
-- Description: Runs the queries of the agent; reads only the ai schema.
-- ==============================================================================

CREATE USER ai_reader WITHOUT LOGIN;
GRANT SELECT ON SCHEMA::ai TO ai_reader;
GO
