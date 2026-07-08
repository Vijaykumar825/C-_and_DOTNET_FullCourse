-- the first command shud be create a new database

create database practDb

use practdb

-- create table student 
-- DDL
create table student
( rn int,
name varchar(20),
address varchar(50),
marks int)

-- add records
-- DML
insert into student values(1, 'Ajay Kumar Sood', 'A90, Delhi', 90)

-- DQL
select * from student
insert into student values
(2, 'Vijay Kumar Sood', 'A95, Delhi', 78),
(3, 'Sagar', 'V67, Old Delhi', 87)
,
(4, 'Ravi Chopra', 'C95, New Delhi', 18)
,
(5, 'Prateek Kumar', 'A845, Delhi', 78)

select * from student
-- projetion , display some columns
  -- dispaly name , marks 
 select name, marks from student 

-- display names, add 10 to marks 
select name , marks + 10 from student
-- change column headings
select name As 'Student Name', marks + 10 AS 'Updated Marks' from student 
select name 'Student Name', marks + 10 'Updated Marks' from student 

-- selection , gives some selected records , acheived thru using where clause


select * from student	 where rn =2

select * from student	 where rn>2

select * from student	 where rn >2 and rn < 4

-- to replace AND we can use BETWEEN operator

select * from student where rn between 2 and 4

select * from student where rn= 1 or rn =3

-- we can replace or with IN operator

select * from student where rn In (1,3)

-- where names start with a
-- we use 2 wild card characters
-- % > which means any number of character
-- _ > exacly 1 character
-- LIKE is a pattern matching oprerator 
select * from student where name LIKE 'A%' 
select * from student where name LIKE '%d' 

select * from student where name LIKE '_____' 

select * from student where name LIKE '_a%'
-- update records
-- DML
update student set marks = marks + 10 where rn IN(1,4) 
-- DML
-- delete
delete student where rn = 9