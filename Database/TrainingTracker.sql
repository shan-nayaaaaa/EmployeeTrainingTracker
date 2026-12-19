/* ============================================================
   EmployeeTrainingTracker - SQL Server database script
   Run this ONCE in SQL Server Management Studio (SSMS).
   ============================================================ */

IF DB_ID(N'EmployeeTrainingTrackerDB') IS NULL
    CREATE DATABASE EmployeeTrainingTrackerDB;
GO

USE EmployeeTrainingTrackerDB;
GO

/* ---------- Trainees ---------- */
CREATE TABLE dbo.Trainees (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_Trainees PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Position  NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Trainees_Name UNIQUE (Name)
);

/* ---------- Trainings ---------- */
CREATE TABLE dbo.Trainings (
    Id    INT IDENTITY(1,1) CONSTRAINT PK_Trainings PRIMARY KEY,
    Name  NVARCHAR(150) NOT NULL,
    Date  DATE          NOT NULL,
    CONSTRAINT UQ_Trainings_Name UNIQUE (Name)
);

/* ---------- Which trainee is in which training (and progress) ----------
   Status: 1 = Not Started, 2 = In Progress, 3 = Completed            */
CREATE TABLE dbo.TrainingStatuses (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_TrainingStatuses PRIMARY KEY,
    TraineeId   INT NOT NULL,
    TrainingId  INT NOT NULL,
    Status      TINYINT NOT NULL,
    CONSTRAINT FK_Statuses_Trainee  FOREIGN KEY (TraineeId)
        REFERENCES dbo.Trainees(Id)  ON DELETE CASCADE,
    CONSTRAINT FK_Statuses_Training FOREIGN KEY (TrainingId)
        REFERENCES dbo.Trainings(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_Statuses_Trainee_Training UNIQUE (TraineeId, TrainingId),
    CONSTRAINT CK_Statuses_Status CHECK (Status IN (1, 2, 3))
);

/* ---------- Login accounts (password is stored as salted hash) ---------- */
CREATE TABLE dbo.Users (
    Username      NVARCHAR(50)  NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Salt          NVARCHAR(100) NOT NULL,
    PasswordHash  NVARCHAR(200) NOT NULL
);
GO

/* ---------- Optional sample data ---------- */
INSERT INTO dbo.Trainees (Name, Position) VALUES
    (N'Maria Santos', N'Cashier'),
    (N'Juan Dela Cruz', N'Technician');
    (N'Ana Reyes', N'HR Associate');

INSERT INTO dbo.Trainings (Name, Date) VALUES
    (N'Safety Orientation', '2027-01-15'),
    (N'Customer Service Basics', '2027-02-01');
    (N'Cybersecurity Awareness', '2026-12-15');

INSERT INTO dbo.TrainingStatuses (TraineeId, TrainingId, Status) VALUES
    (1, 1, 3),
    (1, 2, 2),
    (2, 1, 1);
GO
