CREATE TABLE student
(
 rn INT PRIMARY KEY,
 name VARCHAR(20) NOT NULL,
 address VARCHAR(50),
 marks INT CHECK (marks BETWEEN 0 AND 100),
 dateofbirth DATE 
     CHECK (YEAR(dateofbirth) BETWEEN 2002 AND 2010) 
     DEFAULT '2005-01-01',
 gender CHAR(1) CHECK (gender IN ('M','F'))
);

INSERT INTO student VALUES
(1,'Ajay','Delhi',78,'2009-12-12','M'),
(2,'Vijay','Hyderabad',78,'2009-12-01','M'),
(3,'Naruto','Leaf Village',58,'2003-08-02','M'),
(4,'Luffy','East Blue',78,'2003-02-03','M'),
(5,'Hinata','Leaf Village',68,'2005-01-11','F'),
(6,'Luna','Vizac',98,'2004-08-01','F');

SELECT * FROM student;




CREATE TABLE stud
(
 rn INT CONSTRAINT pk PRIMARY KEY,
 name VARCHAR(20) NOT NULL,
 address VARCHAR(50) CONSTRAINT unique_address UNIQUE,
 marks INT NOT NULL 
     CONSTRAINT marks_con CHECK (marks BETWEEN 0 AND 100),
 dateofbirth DATE 
     CONSTRAINT dob_const CHECK (YEAR(dateofbirth) BETWEEN 2004 AND 2010)
     CONSTRAINT dob_def DEFAULT '2005-01-01',
 gender CHAR(1) 
     CONSTRAINT gender_cons CHECK (gender IN ('M','F'))
);

ALTER TABLE student
ADD grade CHAR(1);


UPDATE student SET grade='A' WHERE rn IN (1,3,5);

UPDATE student SET grade='B' WHERE rn IN (2,4);

UPDATE student SET grade='C' WHERE rn=6;

ALTER TABLE student
ADD sem VARCHAR(20) DEFAULT 'sem' WITH VALUES;

ALTER TABLE student
DROP COLUMN details;

EXEC sp_rename 'student', 'newstudent';

select * from newstudent;
