--task1
use UNIVER
go
create function COUNT_STUDENTS(@f varchar(20)) returns int
as
begin
	return (select count(*) from FACULTY
	join GROUPS on GROUPS.FACULTY = FACULTY.FACULTY
	join STUDENT on GROUPS.IDGROUP = STUDENT.IDGROUP
	where FACULTY.FACULTY = @f)
end

go
alter function COUNT_STUDENTS(@f varchar(20), @prof varchar(20) = null) returns int
as
begin
	if @prof is null
		return (select count(*) from FACULTY
	join GROUPS on GROUPS.FACULTY = FACULTY.FACULTY
	join STUDENT on GROUPS.IDGROUP = STUDENT.IDGROUP
	where FACULTY.FACULTY = @f)
	return (select count(*) from FACULTY
	join GROUPS on GROUPS.FACULTY = FACULTY.FACULTY
	join STUDENT on GROUPS.IDGROUP = STUDENT.IDGROUP
	where (FACULTY.FACULTY = @f) and (GROUPS.PROFESSION = @prof))
end

go
select * from FACULTY
print dbo.COUNT_STUDENTS('ХТиТ')
select FACULTY, dbo.COUNT_STUDENTS(FACULTY, null)[Количество студентов] from FACULTY; 

--task2
go
create function FSUBJECT(@p varchar(20)) returns varchar(300)
as
begin
	declare curs cursor local for
		(select SUBJECT from SUBJECT where PULPIT = @p)
	declare @d varchar(300) = 'Дисциплины: '
	declare @temp varchar(20);
	open curs
	fetch curs into @temp;
	while @@FETCH_STATUS = 0
		begin
		set @temp = rtrim(@temp) + ', '
		set	@d = @d + @temp
		fetch curs into @temp
		end
	close curs
	return @d
end

go
select PULPIT, dbo.FSUBJECT(PULPIT) from PULPIT



--task3
go
create function FFACPUL(@f varchar(20), @p varchar(20)) returns table
as
return 
select PULPIT.*, FACULTY.FACULTY_NAME from PULPIT
left join FACULTY on PULPIT.FACULTY = FACULTY.FACULTY
where
FACULTY.FACULTY = ISNULL(@f, FACULTY.FACULTY)
and
PULPIT.PULPIT = ISNULL(@p, PULPIT.PULPIT)

go
select * from dbo.FFACPUL(null, null)
select * from dbo.FFACPUL('ИТ', null)


--task4
go
create function FTEACHER(@p varchar(20)) returns int
as
begin
	return (select count(*) from PULPIT
	join TEACHER on TEACHER.PULPIT = PULPIT.PULPIT
	where PULPIT.PULPIT = ISNULL(@p, PULPIT.PULPIT))
end

go
select PULPIT, dbo.FTEACHER(PULPIT) from PULPIT
print dbo.FTEACHER(null);

--task5
--5.1

use MyBase_T
go
create function COUNT_BUYERS(@name varchar(20)) returns int
as
begin
return (select count(*) from Заказы where Название_фирмы_заказчика = @name)
end
go
alter function COUNT_BUYERS(@name varchar(20), @len int = null) returns int
as
begin
	return (select count(*) from Заказы where Название_фирмы_заказчика = @name and Длительность_в_минутах = isnull(@len, Длительность_в_минутах))
end

--5.2
go
create function FTELE(@name varchar(20)) returns varchar(300)
as
begin
	declare curs cursor local
	for
	select Название_фирмы_заказчика from Заказы
	where Наименование_передачи = @name
	open curs
	declare @res varchar(300) = 'Передачи: ', @d varchar(30);
	fetch curs into @d
	while @@FETCH_STATUS = 0
		begin
			set @d = rtrim(@d) + ', ';
			set @res = @res + @d;
			fetch curs into @d;
		end
	return @res
end

--5.3
go
create function FTELEORDERS(@f varchar(20), @p varchar(20)) returns table
as
return 
select * from Телепередачи
left join Заказы on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where
Телепередачи.Название_передачи = ISNULL(@f, Телепередачи.Название_передачи)
and
Заказы.Название_фирмы_заказчика = ISNULL(@p, Заказы.Название_фирмы_заказчика)

--5.4
go
create function FBUYERS(@name varchar(20)) returns int
as
begin
	return (select count(*) from Заказы
	where Название_фирмы_заказчика = ISNULL(@name, Название_фирмы_заказчика))
end

--task6
go
use UNIVER
go
    create function FACULTY_REPORT(@c int) returns @fr table
	                        ( [Факультет] varchar(50), [Количество кафедр] int, [Количество групп]  int, 
	                                                                 [Количество студентов] int, [Количество специальностей] int )
	as begin 
                 declare cc CURSOR static for 
	       select FACULTY from FACULTY 
                                                    where dbo.COUNT_STUDENTS(FACULTY, default) > @c; 
	       declare @f varchar(30);
	       open cc;  
                 fetch cc into @f;
	       while @@fetch_status = 0
	       begin
	            insert @fr values( @f,  (select count(PULPIT) from PULPIT where FACULTY = @f), --Добавлено
	            (select count(IDGROUP) from GROUPS where FACULTY = @f),  dbo.COUNT_STUDENTS(@f, default), -- добавлено
	            (select count(PROFESSION) from PROFESSION where FACULTY = @f)   ); -- добавлено 
	            fetch cc into @f;  
	       end;   
                 return; 
	end;
go
create function COUNT_PULPITS(@f varchar(30)) returns int
as
begin
	return (select count(PULPIT) from PULPIT where FACULTY = @f)
end

go
create function COUNT_GROUPS(@f varchar(30)) returns int
as
begin
	return (select count(IDGROUP) from GROUPS where FACULTY = @f)
end

go
create function COUNT_PROFFESSIONS(@f varchar(30)) returns int
as
begin
	return (select count(PROFESSION) from PROFESSION where FACULTY = @f)
end