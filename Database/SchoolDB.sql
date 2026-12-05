-- Lab 6 Exercises 2, 3, 4: SchoolDB Setup Script
IF DB_ID('SchoolDB') IS NULL
    CREATE DATABASE SchoolDB;
GO

USE SchoolDB;
GO

IF OBJECT_ID('dbo.Departments', 'U') IS NULL
BEGIN
    CREATE TABLE Departments (
        DepartmentID INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(50) NOT NULL,
        Budget DECIMAL(18, 2) NOT NULL,
        StartDate DATE NOT NULL
    );

    INSERT INTO Departments (Name, Budget, StartDate) VALUES
    ('Computer Science', 120000.00, '2023-01-01'),
    ('Mathematics', 90000.00, '2023-01-01');
END
GO

IF OBJECT_ID('dbo.Instructors', 'U') IS NULL
BEGIN
    CREATE TABLE Instructors (
        InstructorID INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        HireDate DATE NOT NULL
    );

    INSERT INTO Instructors (FirstName, LastName, HireDate) VALUES
    ('John', 'Doe', '2020-08-15'),
    ('Trung', 'Pham', '2021-01-10');
END
GO

IF OBJECT_ID('dbo.Courses', 'U') IS NULL
BEGIN
    CREATE TABLE Courses (
        CourseID INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(100) NOT NULL,
        Credits INT NOT NULL,
        DepartmentID INT FOREIGN KEY REFERENCES Departments(DepartmentID)
    );

    INSERT INTO Courses (Title, Credits, DepartmentID) VALUES
    ('Introduction to Programming', 3, 1),
    ('Database Systems', 4, 1),
    ('Calculus I', 3, 2);
END
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE Students (
        StudentID INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        EnrollmentDate DATE NOT NULL
    );

    INSERT INTO Students (FirstName, LastName, EnrollmentDate) VALUES
    ('Jane', 'Smith', '2023-09-01'),
    ('Alex', 'Wong', '2023-09-01'),
    ('Maria', 'Garcia', '2024-02-15');
END
GO

IF OBJECT_ID('dbo.Enrollments', 'U') IS NULL
BEGIN
    CREATE TABLE Enrollments (
        EnrollmentID INT PRIMARY KEY IDENTITY(1,1),
        CourseID INT FOREIGN KEY REFERENCES Courses(CourseID),
        StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
        Grade DECIMAL(3, 2)
    );

    INSERT INTO Enrollments (CourseID, StudentID, Grade) VALUES
    (1, 1, 3.50),
    (1, 2, 3.80),
    (2, 1, 4.00),
    (3, 3, 3.20);
END
GO

IF OBJECT_ID('dbo.tblUser', 'U') IS NULL
BEGIN
    CREATE TABLE tblUser (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        FullName NVARCHAR(100) NULL
    );

    INSERT INTO tblUser (Username, Password, Email, FullName) VALUES
    ('admin', 'admin123', 'admin@tdtu.edu.vn', 'System Administrator'),
    ('student', '123456', 'student@tdtu.edu.vn', 'Demo Student');
END
GO
