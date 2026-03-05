-- ============================================
-- Seed Data for Employee Management System
-- Run after schema.sql
-- ============================================

USE EmpMgmtSysDb;
GO

-- ============================================
-- CLEANUP: Truncate existing data (if re-running)
-- ============================================
DELETE FROM Messages;
DELETE FROM Attendance;
DELETE FROM LeaveRequests;
DELETE FROM LeaveBalances;
DELETE FROM Letters;
DELETE FROM Announcements;
DELETE FROM ApprovalRequests;
DELETE FROM Users;
GO

-- ============================================
-- Seed Departments
-- ============================================
INSERT INTO Departments
    (Name, Description)
VALUES
    ('Engineering', 'Software Development and IT'),
    ('Human Resources', 'HR and People Operations'),
    ('Marketing', 'Marketing and Communications'),
    ('Finance', 'Finance and Accounting'),
    ('Operations', 'Business Operations');
GO

-- ============================================
-- Seed CEO User
-- Password: Ceo@123 (BCrypt hash)
-- ============================================
INSERT INTO Users
    (Email, PasswordHash, FirstName, LastName, Phone, Role, Status, DepartmentId, JobTitle, Salary, DateOfJoining)
VALUES
    (
        'ceo@empmgmt.com',
        '$2a$11$yrgF1QComJsIpUQzhUmg8emWr8b/PWJY28uFsNofinlxpFfx/o4Y.',
        'Rajesh',
        'Sharma',
        '+91-9000000001',
        3, -- CEO role
        1, -- Active status
        NULL, -- No department (CEO)
        'Chief Executive Officer',
        500000.00,
        '2020-01-01'
);
GO

-- ============================================
-- Seed Admin User
-- Password: Admin@123 (BCrypt hash)
-- ============================================
INSERT INTO Users
    (Email, PasswordHash, FirstName, LastName, Phone, Role, Status, DepartmentId, JobTitle, Salary, DateOfJoining)
VALUES
    (
        'admin@empmgmt.com',
        '$2a$11$tfU1Whrtr4kf71CNWFCg3ug22MKmAKw9nAft/qNaLDjMtQBfuJpyG',
        'System',
        'Admin',
        '+91-9999999999',
        2, -- Admin role
        1, -- Active status
        2, -- HR Department
        'System Administrator',
        150000.00,
        GETUTCDATE()
);
GO

-- ============================================
-- Seed Sample Employees
-- Password for all: Test@123
-- ============================================
INSERT INTO Users
    (Email, PasswordHash, FirstName, LastName, Phone, Role, Status, DepartmentId, JobTitle, Salary, DateOfJoining)
VALUES
    ('john.doe@empmgmt.com', '$2a$11$Ofu4VKotgEG/BTi822noxuUlBr1HEHeUtOjd1WVC4LcD6pM7U9Vji', 'John', 'Doe', '+91-9876543210', 0, 1, 1, 'Software Engineer', 75000.00, '2024-01-15'),
    ('jane.smith@empmgmt.com', '$2a$11$Ofu4VKotgEG/BTi822noxuUlBr1HEHeUtOjd1WVC4LcD6pM7U9Vji', 'Jane', 'Smith', '+91-9876543211', 0, 1, 1, 'Senior Developer', 95000.00, '2023-06-20'),
    ('mike.wilson@empmgmt.com', '$2a$11$Ofu4VKotgEG/BTi822noxuUlBr1HEHeUtOjd1WVC4LcD6pM7U9Vji', 'Mike', 'Wilson', '+91-9876543212', 0, 1, 3, 'Marketing Manager', 85000.00, '2024-03-01'),
    ('sara.jones@empmgmt.com', '$2a$11$Ofu4VKotgEG/BTi822noxuUlBr1HEHeUtOjd1WVC4LcD6pM7U9Vji', 'Sara', 'Jones', '+91-9876543213', 0, 0, NULL, 'Intern', 25000.00, '2025-01-10');
GO

-- ============================================
-- Seed Sample Leave Balances (for current year)
-- ============================================
INSERT INTO LeaveBalances
    (UserId, Year, CasualLeaves, SickLeaves, EarnedLeaves, CasualUsed, SickUsed, EarnedUsed)
VALUES
    (2, 2026, 12, 12, 15, 2, 1, 0),
    (3, 2026, 12, 12, 15, 0, 0, 3),
    (4, 2026, 12, 12, 15, 1, 0, 0);
GO

-- ============================================
-- Seed Sample Announcements
-- ============================================
INSERT INTO Announcements
    (Title, Content, PostedById, IsActive)
VALUES
    ('Welcome to the New Year!', 'Happy New Year 2026! Wishing everyone a productive and successful year ahead. Let''s make it a great one!', 1, 1),
    ('Office Renovation Notice', 'Please note that the 3rd floor will be under renovation from March 10-20. Please plan accordingly.', 1, 1),
    ('Annual Team Outing', 'Our annual team outing is scheduled for April 15, 2026. Details will be shared soon. Stay tuned!', 1, 1);
GO

-- ============================================
-- Seed Sample Messages
-- ============================================
INSERT INTO Messages
    (SenderId, ReceiverId, Subject, Body, IsRead, CreatedAt)
VALUES
    (1, 2, 'Welcome aboard!', 'Hi John, welcome to the team! Please complete your onboarding documents by end of this week.', 1, GETUTCDATE()),
    (2, 1, 'Re: Welcome aboard!', 'Thank you! I have started with the documentation. Will complete it by Friday.', 0, GETUTCDATE()),
    (1, 3, 'Project Update Required', 'Hi Jane, please send me the latest status update on the EMS project when you get a chance.', 0, GETUTCDATE());
GO

-- ============================================
-- Seed Sample Leave Requests
-- ============================================
INSERT INTO LeaveRequests
    (UserId, LeaveType, StartDate, EndDate, Reason, Status, ApprovedById, AdminRemarks)
VALUES
    (2, 0, '2026-03-15', '2026-03-16', 'Family function', 1, 1, 'Approved'),
    (3, 1, '2026-03-20', '2026-03-22', 'Not feeling well', 0, NULL, NULL),
    (2, 2, '2026-04-01', '2026-04-05', 'Annual vacation', 0, NULL, NULL);
GO

PRINT 'Seed data inserted successfully!';
PRINT '';
PRINT '=== Default Login Credentials ===';
PRINT 'Admin: admin@empmgmt.com / Admin@123';
PRINT 'NOTE: You need to generate proper BCrypt hashes for these passwords.';
PRINT 'Use the /api/auth/register endpoint to create users with proper password hashing.';
GO
