
USE RPI;
GO

SELECT
    UserId,
    FirstName,
    LastName,
    Email
FROM dbo.Users
ORDER BY UserId;
