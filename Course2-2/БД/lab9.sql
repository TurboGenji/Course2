--task1
declare @1 char = 'd',
@2 varchar(4) = 'БГТУ',
@3 datetime = getdate(),
@4 time = '18:00',
@5 int,
@6 smallint,
@7 tinyint,
@8 numeric(12,5);

select @1 = 's', @4 = SYSDATETIME();

set @5 = 10;
set @7 = 2;
set @6 = 8;
set @8 = 19;

select @1 [@1], @2 [@2], @3 [@3];
print '@4 = ' + cast(@4 as varchar(10));
print '@5 = ' + cast(@5 as varchar(10));
print '@6 = ' + cast(@6 as varchar(10));
print '@7 = ' + cast(@7 as varchar(10));
print '@8 = ' + cast(@8 as varchar(10));

go
--task2
use UNIVER
declare @sum int = (select sum(AUDITORIUM.AUDITORIUM_CAPACITY) from AUDITORIUM);
if @sum < 200
begin 
	print 'Общая вместимость: ' + cast(@sum as varchar(10));
end
else 
begin
declare @average int = @sum/(select count(*) from AUDITORIUM);
select cast(@average as varchar(10)) [Средняя вместимость:];
select cast((select count(*) from AUDITORIUM) as varchar(10)) [Количество аудиторий:];
select * from AUDITORIUM
where AUDITORIUM.AUDITORIUM_CAPACITY < @average;
select cast(round(cast((cast((select count(*) from AUDITORIUM where AUDITORIUM.AUDITORIUM_CAPACITY < @average) as real)/cast((select count(*) from AUDITORIUM) as real)) as real) * 100,2) as varchar(4)) + '%' [Процент меньше средней]
end


go
--task3
print @@rowcount;
print @@version;
print @@spid;
print @@error;
print @@servername;
print @@trancount;
print @@fetch_status;
print @@nestlevel;

--task4
--4.1
go
declare @x real = 10, @t real = 11;
declare @z real;
if @t>@x 
set @z = power(sin(@x), 2);
else
if @t<@x
set @z = 4 * (@t+@x);
else
set @z = 1- EXP(@x-2);
print @z
go
--4.2
declare @student varchar(50) = 'Терехович Алексей Сергеевич', @indexOfSpace int = 1;
declare @spaceOrNot char = substring(@student, @indexOfSpace, 1);
while @spaceOrNot != ' '
begin
	set @spaceOrNot = SUBSTRING(@student, @indexOfSpace, 1);
	set @indexOfSpace = @indexOfSpace + 1;
end
declare @newStudent varchar(50) = substring(@student, 1, @indexOfSpace - 1);
declare @firstName char(3) = substring(@student, @indexOfSpace, 1) + '. ';
set @spaceOrNot = SUBSTRING(@student, @indexOfSpace, 1);
while @spaceOrNot != ' '
begin
	set @spaceOrNot = SUBSTRING(@student, @indexOfSpace, 1);
	set @indexOfSpace = @indexOfSpace + 1;
end
declare @secondName char(2) = substring(@student, @indexOfSpace, 1) + '.';
print @newStudent + @firstName + @secondName


--4.2.2
go
declare @student varchar(50) = 'Терехович Алексей Сергеевич';
declare @newStudent varchar(50) = substring(@student, 1, CHARINDEX(' ', @student)) + ' ';
declare @changedStudent varchar(50) = substring(@student, CHARINDEX(' ', @student) + 1, LEN(@student));
set @newStudent = @newStudent + SUBSTRING(@changedStudent, 1, 1) + '. ';
set @changedStudent = SUBSTRING(@changedStudent, charindex(' ', @changedStudent) + 1, LEN(@changedStudent));
set @newStudent = @newStudent + SUBSTRING(@changedStudent, 1, 1) + '.';
print @newStudent;
--4.3
go
declare @nextMonth date = DATEADD(MONTH, 1, GETDATE());
declare @Month varchar = MONTH(@nextMonth);
select *
from STUDENT
where cast(MONTH(STUDENT.BDAY) as varchar(3)) = @Month;

--4.4
go
declare @IdGroup int = 6;
select DATENAME(WEEKDAY, prog.PDATE)[Название] from GROUPS gr
join STUDENT st on st.IDGROUP = gr.IDGROUP
join PROGRESS prog on prog.IDSTUDENT = st.IDSTUDENT
where gr.IDGROUP = @IdGroup
group by prog.PDATE;

--task5
go
if (select PROGRESS.NOTE from PROGRESS where IDSTUDENT = 1001) > 4
print 'Passed';
else
print 'Failed'


--task6
go
declare @results table (
Результат nvarchar(50),
Количество int
);
insert into @results
select
case
when PROGRESS.NOTE >= 8 then 'ОТЛИЧНО'
when PROGRESS.NOTE < 8 and NOTE >= 4 then 'НОРМАЛЬНО'
when NOTE < 4 then 'УЖАСНО'
end Результат, count(*)
from PROGRESS
group by case
when PROGRESS.NOTE >= 8 then 'ОТЛИЧНО'
when PROGRESS.NOTE < 8 and NOTE >= 4 then 'НОРМАЛЬНО'
when NOTE < 4 then 'УЖАСНО'
end
select Количество from @results where Результат like 'ОТЛИЧНО'
if (select Количество from @results where Результат like 'ОТЛИЧНО') = 0
begin
print 'Вы сдурели так учиться плохо?'
return
end 
print 'В целом всё могло быть хуже'


--task7
go
use UNIVER
CREATE table #EXPLRE
 (   TIND int,  
  TFIELD varchar(100)
);
declare @i int = 0;
while @i < 10
begin
insert into #EXPLRE
values (@i, 'Item' + cast(@i as varchar(100)))
set @i = @i + 1;
end
set @i = 0;

select * from #EXPLRE;

--task8
go
declare @i int = 1;
print @i + 2
print @i + 4
return
print @i + 8

--task9
use MyBase_T
begin try
insert into Телепередачи (Название_передачи, Рейтинг, Стоимость_в_минуту)
values ('Звездный путь', 4.3, 13)
end try
begin CATCH  
print ERROR_NUMBER()  
print ERROR_MESSAGE()  
print ERROR_LINE()  
print ERROR_PROCEDURE()  
print ERROR_SEVERITY()  
print ERROR_STATE()  
end catch