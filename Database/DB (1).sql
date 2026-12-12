/* ============================================================
   RPI - Results, Progress, and Issues
   SQL Server Database Schema
   ============================================================ */

CREATE DATABASE RPI;
GO

USE RPI;
GO


/* ============================================================
   USERS CREDENTIALS

   ============================================================ */
/* ============================================================
   USERS
   Employees and managers are stored in the same table.
   ManagerUserId creates the reporting hierarchy.
   ============================================================ */
CREATE TABLE dbo.Users
(
    UserId              INT IDENTITY(1,1) PRIMARY KEY,

    EmployeeNumber      NVARCHAR(50) NULL,

    FirstName           NVARCHAR(100) NOT NULL,
    LastName            NVARCHAR(100) NOT NULL,
    Email               NVARCHAR(255) NOT NULL,

    JobTitle            NVARCHAR(150) NULL,
    Department          NVARCHAR(150) NULL,

    ManagerUserId       INT NULL,

    IsActive            BIT NOT NULL
        CONSTRAINT DF_Users_IsActive DEFAULT 1,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),

    UpdatedAt           DATETIME2 NULL,

    CONSTRAINT UQ_Users_Email UNIQUE (Email),

    CONSTRAINT FK_Users_Manager
        FOREIGN KEY (ManagerUserId)
        REFERENCES dbo.Users(UserId)
);
GO


/* ============================================================
   USER CREDENTIALS
   One row per user. Only a salted password hash is stored,
   never the password. Needs dbo.Users to exist first.
   ============================================================ */

CREATE TABLE dbo.UserCredentials
(
    UserCredentialId   INT IDENTITY(1,1) NOT NULL,
    UserId             INT NOT NULL,
    PasswordHash       VARBINARY(256) NOT NULL,
    PasswordSalt       VARBINARY(128) NOT NULL,
    PasswordChangedAt  DATETIME2 NOT NULL
        CONSTRAINT DF_UserCredentials_PasswordChangedAt DEFAULT (SYSUTCDATETIME()),
    FailedLoginAttempt INT NOT NULL
        CONSTRAINT DF_UserCredentials_FailedLoginAttempt DEFAULT (0),
    CONSTRAINT PK_UserCredentials PRIMARY KEY (UserCredentialId),
    CONSTRAINT UQ_UserCredentials_UserId UNIQUE (UserId),
    CONSTRAINT FK_UserCredentials_User FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId)
);
GO


/* ============================================================
   FISCAL YEARS

   Example:
   FY2027
   Start: April 1, 2026
   End:   March 31, 2027
   ============================================================ */

CREATE TABLE dbo.FiscalYears
(
    FiscalYearId        INT IDENTITY(1,1) PRIMARY KEY,

    Name                NVARCHAR(50) NOT NULL,

    StartDate           DATE NOT NULL,
    EndDate             DATE NOT NULL,

    IsActive            BIT NOT NULL
        CONSTRAINT DF_FiscalYears_IsActive DEFAULT 0,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_FiscalYears_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT UQ_FiscalYears_Name UNIQUE (Name),

    CONSTRAINT CK_FiscalYears_Dates
        CHECK (EndDate > StartDate)
);
GO


/* ============================================================
   GOAL STATUS

   Rather than hard-coding status strings into Goals,
   use a lookup table.
   ============================================================ */

CREATE TABLE dbo.GoalStatuses
(
    GoalStatusId        TINYINT PRIMARY KEY,

    Code                VARCHAR(20) NOT NULL,
    Name                NVARCHAR(50) NOT NULL,
    Description         NVARCHAR(250) NULL,

    SortOrder           TINYINT NOT NULL,

    CONSTRAINT UQ_GoalStatuses_Code UNIQUE (Code)
);
GO


INSERT INTO dbo.GoalStatuses
(
    GoalStatusId,
    Code,
    Name,
    Description,
    SortOrder
)
VALUES
(1, 'GREEN',  'On Track',         'Goal is progressing as expected.', 1),
(2, 'YELLOW', 'Needs Attention',  'Goal requires attention or may be at risk.', 2),
(3, 'RED',    'Behind Schedule',  'Goal is behind schedule or blocked.', 3);
GO


/* ============================================================
   GOALS

   Annual goals assigned to an employee.

   CreatedByUserId will normally be the manager, but keeping
   this generic gives us flexibility later.
   ============================================================ */

CREATE TABLE dbo.Goals
(
    GoalId              BIGINT IDENTITY(1,1) PRIMARY KEY,

    FiscalYearId        INT NOT NULL,
    EmployeeUserId      INT NOT NULL,
    CreatedByUserId     INT NOT NULL,

    Title               NVARCHAR(250) NOT NULL,

    Description         NVARCHAR(MAX) NULL,

    /* What does success/result look like? */
    ExpectedResult      NVARCHAR(MAX) NULL,

    StartDate           DATE NULL,
    TargetDate          DATE NULL,

    /* Optional weighting if goals have different importance */
    Weight              DECIMAL(5,2) NULL,

    DisplayOrder        INT NOT NULL
        CONSTRAINT DF_Goals_DisplayOrder DEFAULT 0,

    IsActive            BIT NOT NULL
        CONSTRAINT DF_Goals_IsActive DEFAULT 1,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_Goals_CreatedAt DEFAULT SYSUTCDATETIME(),

    UpdatedAt           DATETIME2 NULL,

    CONSTRAINT FK_Goals_FiscalYear
        FOREIGN KEY (FiscalYearId)
        REFERENCES dbo.FiscalYears(FiscalYearId),

    CONSTRAINT FK_Goals_Employee
        FOREIGN KEY (EmployeeUserId)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_Goals_CreatedBy
        FOREIGN KEY (CreatedByUserId)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Goals_Weight
        CHECK (Weight IS NULL OR (Weight >= 0 AND Weight <= 100)),

    CONSTRAINT CK_Goals_Dates
        CHECK (
            TargetDate IS NULL
            OR StartDate IS NULL
            OR TargetDate >= StartDate
        )
);
GO


/* ============================================================
   GOAL UPDATES

   This is one of the most important tables.

   DO NOT store only the latest Progress/Issues on Goals.

   Every update is stored so we have history:

   Goal
      Jan 10 -> Green
      Feb 15 -> Green
      Mar 20 -> Yellow
      Apr 12 -> Red

   This lets us show trends and previous 1:1 discussions.
   ============================================================ */

CREATE TABLE dbo.GoalUpdates
(
    GoalUpdateId        BIGINT IDENTITY(1,1) PRIMARY KEY,

    GoalId              BIGINT NOT NULL,

    UpdatedByUserId     INT NOT NULL,

    GoalStatusId        TINYINT NOT NULL,

    Progress            NVARCHAR(MAX) NULL,

    Issues              NVARCHAR(MAX) NULL,

    NextSteps           NVARCHAR(MAX) NULL,

    /* Optional numeric progress */
    PercentComplete     DECIMAL(5,2) NULL,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_GoalUpdates_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_GoalUpdates_Goal
        FOREIGN KEY (GoalId)
        REFERENCES dbo.Goals(GoalId),

    CONSTRAINT FK_GoalUpdates_User
        FOREIGN KEY (UpdatedByUserId)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_GoalUpdates_Status
        FOREIGN KEY (GoalStatusId)
        REFERENCES dbo.GoalStatuses(GoalStatusId),

    CONSTRAINT CK_GoalUpdates_Percent
        CHECK (
            PercentComplete IS NULL
            OR (PercentComplete >= 0 AND PercentComplete <= 100)
        )
);
GO


/* ============================================================
   ONE-ON-ONE MEETINGS
   ============================================================ */

CREATE TABLE dbo.OneOnOneMeetings
(
    MeetingId           BIGINT IDENTITY(1,1) PRIMARY KEY,

    FiscalYearId        INT NOT NULL,

    EmployeeUserId      INT NOT NULL,
    ManagerUserId       INT NOT NULL,

    ScheduledAt         DATETIME2 NOT NULL,

    CompletedAt         DATETIME2 NULL,

    MeetingNotes        NVARCHAR(MAX) NULL,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_OneOnOneMeetings_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    UpdatedAt           DATETIME2 NULL,

    CONSTRAINT FK_OneOnOne_FiscalYear
        FOREIGN KEY (FiscalYearId)
        REFERENCES dbo.FiscalYears(FiscalYearId),

    CONSTRAINT FK_OneOnOne_Employee
        FOREIGN KEY (EmployeeUserId)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_OneOnOne_Manager
        FOREIGN KEY (ManagerUserId)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_OneOnOne_DifferentUsers
        CHECK (EmployeeUserId <> ManagerUserId)
);
GO


/* ============================================================
   MEETING GOAL REVIEWS

   Connects a particular goal/update with a 1:1 meeting.

   This lets us know exactly what was reviewed during a
   particular meeting.
   ============================================================ */

CREATE TABLE dbo.MeetingGoalReviews
(
    MeetingGoalReviewId BIGINT IDENTITY(1,1) PRIMARY KEY,

    MeetingId           BIGINT NOT NULL,
    GoalId              BIGINT NOT NULL,

    /* The employee's update reviewed during the meeting */
    GoalUpdateId        BIGINT NULL,

    ManagerNotes        NVARCHAR(MAX) NULL,

    AgreedNextSteps     NVARCHAR(MAX) NULL,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_MeetingGoalReviews_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_MeetingGoalReviews_Meeting
        FOREIGN KEY (MeetingId)
        REFERENCES dbo.OneOnOneMeetings(MeetingId),

    CONSTRAINT FK_MeetingGoalReviews_Goal
        FOREIGN KEY (GoalId)
        REFERENCES dbo.Goals(GoalId),

    CONSTRAINT FK_MeetingGoalReviews_Update
        FOREIGN KEY (GoalUpdateId)
        REFERENCES dbo.GoalUpdates(GoalUpdateId),

    CONSTRAINT UQ_MeetingGoalReviews
        UNIQUE (MeetingId, GoalId)
);
GO


/* ============================================================
   OPTIONAL ACTION ITEMS

   Things agreed during a 1:1:
   - Employee needs to finish X
   - Manager needs to remove blocker Y
   - Follow up with another team
   ============================================================ */

CREATE TABLE dbo.ActionItems
(
    ActionItemId        BIGINT IDENTITY(1,1) PRIMARY KEY,

    MeetingId           BIGINT NOT NULL,

    GoalId              BIGINT NULL,

    AssignedToUserId    INT NOT NULL,

    Description         NVARCHAR(1000) NOT NULL,

    DueDate             DATE NULL,

    IsCompleted         BIT NOT NULL
        CONSTRAINT DF_ActionItems_IsCompleted DEFAULT 0,

    CompletedAt         DATETIME2 NULL,

    CreatedAt           DATETIME2 NOT NULL
        CONSTRAINT DF_ActionItems_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_ActionItems_Meeting
        FOREIGN KEY (MeetingId)
        REFERENCES dbo.OneOnOneMeetings(MeetingId),

    CONSTRAINT FK_ActionItems_Goal
        FOREIGN KEY (GoalId)
        REFERENCES dbo.Goals(GoalId),

    CONSTRAINT FK_ActionItems_AssignedTo
        FOREIGN KEY (AssignedToUserId)
        REFERENCES dbo.Users(UserId)
);
GO


/* ============================================================
   INDEXES
   ============================================================ */

CREATE INDEX IX_Users_ManagerUserId
ON dbo.Users(ManagerUserId);
GO

CREATE INDEX IX_Goals_Employee_FiscalYear
ON dbo.Goals(EmployeeUserId, FiscalYearId);
GO

CREATE INDEX IX_Goals_FiscalYear
ON dbo.Goals(FiscalYearId);
GO

CREATE INDEX IX_GoalUpdates_Goal_CreatedAt
ON dbo.GoalUpdates(GoalId, CreatedAt DESC);
GO

CREATE INDEX IX_OneOnOne_Employee_Date
ON dbo.OneOnOneMeetings(EmployeeUserId, ScheduledAt DESC);
GO

CREATE INDEX IX_OneOnOne_Manager_Date
ON dbo.OneOnOneMeetings(ManagerUserId, ScheduledAt DESC);
GO

CREATE INDEX IX_ActionItems_AssignedTo
ON dbo.ActionItems(AssignedToUserId, IsCompleted);
GO


/* ============================================================
   VIEW: CURRENT GOAL STATUS

   Returns the most recent update for every goal.
   Very useful for the employee/manager dashboard.
   ============================================================ */

CREATE VIEW dbo.vw_CurrentGoalStatus
AS

SELECT
    g.GoalId,
    g.FiscalYearId,
    g.EmployeeUserId,
    g.Title,
    g.Description,
    g.ExpectedResult,
    g.TargetDate,
    g.Weight,

    gu.GoalUpdateId,
    gu.GoalStatusId,

    gs.Code AS StatusCode,
    gs.Name AS StatusName,

    gu.Progress,
    gu.Issues,
    gu.NextSteps,
    gu.PercentComplete,

    gu.CreatedAt AS LastUpdatedAt,
    gu.UpdatedByUserId

FROM dbo.Goals g

OUTER APPLY
(
    SELECT TOP 1
        u.GoalUpdateId,
        u.GoalStatusId,
        u.Progress,
        u.Issues,
        u.NextSteps,
        u.PercentComplete,
        u.CreatedAt,
        u.UpdatedByUserId
    FROM dbo.GoalUpdates u
    WHERE u.GoalId = g.GoalId
    ORDER BY
        u.CreatedAt DESC,
        u.GoalUpdateId DESC
) gu

LEFT JOIN dbo.GoalStatuses gs
    ON gs.GoalStatusId = gu.GoalStatusId

WHERE g.IsActive = 1;
GO