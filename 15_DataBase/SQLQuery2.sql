use EmpDb;
CREATE TABLE Users1 (
    Id INT PRIMARY KEY,
    Name NVARCHAR(100),
    DateOfBirth DATE,
    DateOfJoining DATE,
    Salary DECIMAL(10,2) NULL,
    Dept NVARCHAR(20),
    Password NVARCHAR(100)
);