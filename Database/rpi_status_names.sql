/* =====================================================================
   RPI - Rename the sample statuses to On time / Delayed / Behind schedule
   Run once against the RPI database. Existing updates keep their status
   because only the code and name change, not the id.
   ===================================================================== */
USE RPI;
GO

UPDATE dbo.GoalStatuses
SET Code = 'ON_TIME', Name = 'On time', Description = 'Progressing as planned'
WHERE Code IN ('GREEN', 'ON_TRACK');

UPDATE dbo.GoalStatuses
SET Code = 'DELAYED', Name = 'Delayed', Description = 'Running late and needs attention'
WHERE Code IN ('YELLOW', 'NEEDS_ATTENTION');

UPDATE dbo.GoalStatuses
SET Code = 'BEHIND_SCHEDULE', Name = 'Behind schedule', Description = 'Off track and needs help'
WHERE Code IN ('RED', 'BEHIND');
GO

SELECT GoalStatusId, Code, Name, SortOrder FROM dbo.GoalStatuses ORDER BY SortOrder;
GO
