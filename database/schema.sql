-- ============================================
-- Employee Management System - Database Schema
-- SQL Server (MSSQL)
-- ============================================

-- Create Database
IF NOT EXISTS (SELECT name
FROM sys.databases
WHERE name = 'EmpMgmtSysDb')
BEGIN
    CREATE DATABASE EmpMgmtSysDb;
END
GO

USE EmpMgmtSysDb;
GO

-- ============================================
-- Departments Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='Departments' AND xtype='U')
BEGIN
    CREATE TABLE Departments
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ============================================
-- Users Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20) NULL,
        Role INT NOT NULL DEFAULT 0,
        -- 0=Employee, 1=Manager, 2=Admin, 3=CEO
        Status INT NOT NULL DEFAULT 0,
        -- 0=PendingApproval, 1=Active, 2=Inactive, 3=Suspended
        DepartmentId INT NULL,
        JobTitle NVARCHAR(100) NULL,
        Salary DECIMAL(18,2) NOT NULL DEFAULT 0,
        DateOfJoining DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ProfileImageUrl NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Users_Department FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
    );

    CREATE INDEX IX_Users_Email ON Users(Email);
    CREATE INDEX IX_Users_DepartmentId ON Users(DepartmentId);
    CREATE INDEX IX_Users_Status ON Users(Status);
END
GO

-- ============================================
-- Leave Requests Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='LeaveRequests' AND xtype='U')
BEGIN
    CREATE TABLE LeaveRequests
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        LeaveType INT NOT NULL,
        -- 0=Casual, 1=Sick, 2=Earned, 3=Maternity, 4=Paternity, 5=Unpaid
        StartDate DATETIME2 NOT NULL,
        EndDate DATETIME2 NOT NULL,
        Reason NVARCHAR(1000) NOT NULL,
        Status INT NOT NULL DEFAULT 0,
        -- 0=Pending, 1=Approved, 2=Rejected, 3=Cancelled
        ApprovedById INT NULL,
        AdminRemarks NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_LeaveRequests_User FOREIGN KEY (UserId) REFERENCES Users(Id),
        CONSTRAINT FK_LeaveRequests_Approver FOREIGN KEY (ApprovedById) REFERENCES Users(Id)
    );

    CREATE INDEX IX_LeaveRequests_UserId ON LeaveRequests(UserId);
    CREATE INDEX IX_LeaveRequests_Status ON LeaveRequests(Status);
END
GO

-- ============================================
-- Leave Balances Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='LeaveBalances' AND xtype='U')
BEGIN
    CREATE TABLE LeaveBalances
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Year INT NOT NULL,
        CasualLeaves INT NOT NULL DEFAULT 12,
        SickLeaves INT NOT NULL DEFAULT 12,
        EarnedLeaves INT NOT NULL DEFAULT 15,
        CasualUsed INT NOT NULL DEFAULT 0,
        SickUsed INT NOT NULL DEFAULT 0,
        EarnedUsed INT NOT NULL DEFAULT 0,

        CONSTRAINT FK_LeaveBalances_User FOREIGN KEY (UserId) REFERENCES Users(Id),
        CONSTRAINT UQ_LeaveBalances_UserYear UNIQUE (UserId, Year)
    );
END
GO

-- ============================================
-- Messages Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='Messages' AND xtype='U')
BEGIN
    CREATE TABLE Messages
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        SenderId INT NOT NULL,
        ReceiverId INT NOT NULL,
        ParentMessageId INT NULL,
        Subject NVARCHAR(255) NOT NULL,
        Body NVARCHAR(MAX) NOT NULL,
        IsRead BIT NOT NULL DEFAULT 0,
        IsStarred BIT NOT NULL DEFAULT 0,
        IsDeletedBySender BIT NOT NULL DEFAULT 0,
        IsDeletedByReceiver BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Messages_Sender FOREIGN KEY (SenderId) REFERENCES Users(Id),
        CONSTRAINT FK_Messages_Receiver FOREIGN KEY (ReceiverId) REFERENCES Users(Id),
        CONSTRAINT FK_Messages_Parent FOREIGN KEY (ParentMessageId) REFERENCES Messages(Id)
    );

    CREATE INDEX IX_Messages_ReceiverId ON Messages(ReceiverId);
    CREATE INDEX IX_Messages_SenderId ON Messages(SenderId);
    CREATE INDEX IX_Messages_IsRead ON Messages(IsRead);
END
GO

-- ============================================
-- Attendance Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='Attendance' AND xtype='U')
BEGIN
    CREATE TABLE Attendance
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Date DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ClockIn DATETIME2 NULL,
        ClockOut DATETIME2 NULL,
        Notes NVARCHAR(500) NULL,

        CONSTRAINT FK_Attendance_User FOREIGN KEY (UserId) REFERENCES Users(Id)
    );

    CREATE INDEX IX_Attendance_UserId ON Attendance(UserId);
    CREATE INDEX IX_Attendance_Date ON Attendance(Date);
END
GO

-- ============================================
-- Announcements Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='Announcements' AND xtype='U')
BEGIN
    CREATE TABLE Announcements
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(255) NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        PostedById INT NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Announcements_PostedBy FOREIGN KEY (PostedById) REFERENCES Users(Id)
    );
END
GO

-- ============================================
-- Letters Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='Letters' AND xtype='U')
BEGIN
    CREATE TABLE Letters
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        IssuedToUserId INT NOT NULL,
        IssuedByUserId INT NOT NULL,
        LetterType INT NOT NULL,
        -- 0=Offer, 1=Warning, 2=Appreciation, 3=Termination, 4=Experience, 5=Other
        Subject NVARCHAR(255) NOT NULL,
        Body NVARCHAR(MAX) NOT NULL,
        IssuedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_Letters_IssuedTo FOREIGN KEY (IssuedToUserId) REFERENCES Users(Id),
        CONSTRAINT FK_Letters_IssuedBy FOREIGN KEY (IssuedByUserId) REFERENCES Users(Id)
    );

    CREATE INDEX IX_Letters_IssuedToUserId ON Letters(IssuedToUserId);
END
GO

-- ============================================
-- Approval Requests Table
-- ============================================
IF NOT EXISTS (SELECT *
FROM sysobjects
WHERE name='ApprovalRequests' AND xtype='U')
BEGIN
    CREATE TABLE ApprovalRequests
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ApprovalType INT NOT NULL,
        -- 0=EmployeeRegistration, 1=DepartmentEdit, 2=ProfileEdit, 3=AdminLeave
        RequestedById INT NOT NULL,
        TargetEntityId INT NULL,
        DataJson NVARCHAR(MAX) NOT NULL DEFAULT '{}',
        Status INT NOT NULL DEFAULT 0,
        -- 0=Pending, 1=Approved, 2=Rejected
        ReviewedById INT NULL,
        ReviewRemarks NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ReviewedAt DATETIME2 NULL,

        CONSTRAINT FK_ApprovalRequests_Requester FOREIGN KEY (RequestedById) REFERENCES Users(Id),
        CONSTRAINT FK_ApprovalRequests_Reviewer FOREIGN KEY (ReviewedById) REFERENCES Users(Id)
    );

    CREATE INDEX IX_ApprovalRequests_Status ON ApprovalRequests(Status);
    CREATE INDEX IX_ApprovalRequests_Type ON ApprovalRequests(ApprovalType);
END
GO

PRINT 'Database schema created successfully!';
GO
