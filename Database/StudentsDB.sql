-- Lab 6 Part 1: StudentsDB Setup Script
IF DB_ID('StudentsDB') IS NULL
    CREATE DATABASE StudentsDB;
GO

USE StudentsDB;
GO

IF OBJECT_ID('dbo.tblStudents', 'U') IS NULL
BEGIN
    CREATE TABLE tblStudents (
        StudentID INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        EnrollmentDate DATE NOT NULL
    );

    INSERT INTO tblStudents (FirstName, LastName, Email, EnrollmentDate) VALUES
    ('Trung', 'Pham', 'trung.pham@seuni.com', '2024-01-15'),
    ('Michael', 'Pham', 'michael.pham@seuni.com', '2024-02-20');
END
GO
