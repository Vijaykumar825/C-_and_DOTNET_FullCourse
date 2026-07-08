use School;
SELECT * FROM INFORMATION_SCHEMA.TABLES;
select * from Staff;
alter table Staff add Salary int;

update Staff set Salary= 50000 where id=1;

update Staff set Salary=40000 where id=2;
update Staff set Salary=50000 where id =3;
update staff set Salary=70000 where id=4;
update staff set Salary=30000 where id=5;


select
	s.name as teacher_name,
	s.teaching_subject,
	c.name as children_name
	
from staff s
inner join children c
on learning_subject=teaching_subject;
