
create database EmpDb;
GO

use EmpDb;

GO
CREATE TABLE Employee
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255),
    Age INT,
	dept NVARCHAR(255)
);

GO
SELECT * FROM Employee;


USE Empdb;
Go

CREATE TABLE ContactInfo (
    ContactId INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    CompanyName NVARCHAR(100),
    EmailId NVARCHAR(100),
    MobileNo BIGINT,
    Designation NVARCHAR(50)
);
GO
SELECT * FROM ContactInfo;