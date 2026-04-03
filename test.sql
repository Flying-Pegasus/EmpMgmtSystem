SELECT *
FROM Users;
SELECT *
FROM Departments
SELECT *
FROM Messages;

SELECT * FROM LeaveRequests;

TRUNCATE TABLE Announcements;

DELETE FROM Users
WHERE Id = 3;


SELECT name
FROM sys.tables;


UPDATE Users
SET Phone='9408706962'
WHERE Id=7;


DELETE FROM Messages
where Id = 8;
UPDATE Users
SET DepartmentId = 1
WHERE Id IN (7,9);
