create table dbo.Students
(
	Id INT IDENTITY(1,1) NOT NULL CONSTRAINT
	PK_Students PRIMARY KEY,
	[Name] NVARCHAR(200) NOT NULL,
	Email NVARCHAR(320) NOT NULL
);

select * from Students

/------------------------------------------------------------------/

insert into Students
(Name,email)
values
('H1','h1@gmail.com.br')

insert into Students
(Name,email)
values
('H2','h2@gmail.com.br')
select * from Students

