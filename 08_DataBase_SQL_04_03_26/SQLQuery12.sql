use EMSDashboard;
select * from Employees;


select * from Employees where FirstName like'a%' and LastName like'%s';

select * from Employees Where Department='Engineering';

select * from Employees where Salary >=90000;

select * from Employees where Status ='Active';
select * from Employees where Email like 'm%';

select TOP 1* from Employees order by CreatedAt DESC; 

select Top 1* from Employees order by UpdatedAt DESC;
select * from Employees where Department IN ('HR','Engineering');


select Department ,count(*) as totalEmployees from Employees group by Department;
select Max(Salary) as highest_salary from Employees;

select max(Salary) as Second_highest from Employees where Salary <(select max(Salary) from Employees);

select Department, count(*) as dept from Employees group by Department having count(*)>1;
select Department,Avg(Salary) as avg_sal from Employees group by Department ;

select Department,min(Salary) as min_sala from Employees group by Department;
select Department,max(Salary) as max_sal from Employees group by Department ;

select Salary from Employees order by Salary ASC;
select Salary from Employees order by Salary DESC;
select Top 3* from Employees order by Salary desc;

select * from Employees where Salary between 70000 and 100000;

select * from Employees where Department<>'HR';
select * from Employees where Department in('Hr','Engineering');




select 
	hr.FirstName as Hr_Employee,
	eng.FirstName as Eng_Employee
from Employees hr
inner join Employees eng
on hr.Department='HR'
and eng.Department='Marketing';

select 
	e.FirstName as Employeename,
	d.FirstName as Coworker,
	e.Department
from Employees e
left join Employees d
on e.Department=d.Department
and e.Id<>d.Id;

select 
	e.FirstName as Employeename,
	d.FirstName as Coworker,
	e.Department
from Employees e
right join Employees d
on e.Department=d.Department
and e.Id<>d.Id;

select e1.FirstName,e2.LastName from Employees e1 cross join Employees e2;

SELECT
    e1.FirstName,
    e2.FirstName,
    e1.Status
FROM Employees e1
JOIN Employees e2
ON e1.Status = e2.Status
AND e1.Id <> e2.Id



select Id,FirstName,LastName,Department,Salary
from(
	select Id,FirstName,LastName,Department,Salary,
	DENSE_RANK() over(Order by Salary DESC)rnk From Employees)x
where rnk=2;


select Id,Name,Salary,Department
from(
	select Id,FirstName+' '+LastName as Name,Salary,Department,
	Dense_Rank() over(PARTITION by Department order by Salary DESC) as rnk from Employees)x
where rnk=2;

select * from Employees s Left join Employees b on s.Id=b.Id;
SELECT
    e.FirstName,
    m.FirstName
FROM Employees e
LEFT JOIN Employees m
ON e.Id = m.Id;
