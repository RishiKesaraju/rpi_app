/* Run this ONCE on your existing RPI database if dbo.UserCredentials does not exist yet.
   (DB.sql is for building a brand-new database from scratch.) */
USE RPI;
GO

IF OBJECT_ID('dbo.UserCredentials', 'U') IS NULL
BEGIN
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
END
GO

SELECT 'UserCredentials columns' AS [check], COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'UserCredentials' ORDER BY ORDINAL_POSITION;
GO
