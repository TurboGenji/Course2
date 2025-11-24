--task1
go
use UNIVER
deallocate subjects 
declare @subject nvarchar(20), @result nvarchar(200);
declare subjects Cursor for select SUBJECT from Subject
where PULPIT like 'ИСиТ';

open subjects;
fetch subjects into @subject;
set @result = @subject;
while @@FETCH_STATUS = 0
begin
set @result = rtrim(@result) + ', ' + @subject;
fetch subjects into @subject;
end
print rtrim(@result)
close subjects
deallocate subjects;

--task2
go
declare subjectsLocal Cursor local for select SUBJECT from Subject
where PULPIT like 'ИСиТ';
declare subjectsGlobal Cursor for select SUBJECT from Subject
where PULPIT like 'ИСиТ';

go
open subjectsLocal;
open subjectsGlobal;
deallocate subjectsGlobal

--task3
go
declare subjectsStatic Cursor local static for select SUBJECT from Subject
where PULPIT like 'ИСиТ';
declare subjectsDynamic Cursor local for select SUBJECT from Subject
where PULPIT like 'ИСиТ';

open subjectsStatic;
print   'Количество строк : '+cast(@@CURSOR_ROWS as varchar(5)); 
update Subject set SUBJECT_NAME = 'NAME' where SUBJECT like 'БД';
close subjectsStatic;
select * from SUBJECT;



go
select * from SUBJECT
update Subject set SUBJECT_NAME = 'Базы данных' where SUBJECT like 'БД';

--task4
go
declare subjects Cursor static local for select SUBJECT from Subject
where PULPIT like 'ИСиТ';
declare @subject nvarchar(20);
open subjects;
fetch subjects into @subject;
print @subject;
fetch next from subjects into @subject;
print @subject;
fetch absolute 3 from subjects into @subject;
print @subject;
fetch absolute -3 from subjects into @subject;
print @subject;
fetch relative 2 from subjects into @subject;
print @subject;
fetch relative - 5 from subjects into @subject;
print @subject;
close subjects;

--task5
go
declare subjects Cursor local for select * from Subject
where PULPIT like 'ИСиТ';
declare @1 nvarchar(20), @2 nvarchar(50), @3 nvarchar(50)
open subjects;
fetch subjects into @1, @2, @3;
update Subject set SUBJECT_NAME = 'Name' where current of subjects;
select * from Subject
close subjects
update Subject set SUBJECT_NAME = 'Базы данных' where SUBJECT like 'БД'

--task6
go
select STUDENT.IDSTUDENT, PROGRESS.NOTE from PROGRESS
join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
declare lessthanfour Cursor local for
select STUDENT.IDSTUDENT, PROGRESS.NOTE from PROGRESS
join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
declare @id int, @mark int;
open lessthanfour;
fetch lessthanfour into @id, @mark;
if @mark <= 4
begin
delete PROGRESS where current of lessthanfour;
delete STUDENT where current of lessthanfour; 
end
while @@FETCH_STATUS = 0
begin
fetch lessthanfour into @id, @mark;
if @id = 1001
update PROGRESS set NOTE = NOTE + 1 where current of lessthanfour
if @mark <= 4
begin
delete PROGRESS where current of lessthanfour;
delete STUDENT where current of lessthanfour;
end
end
select STUDENT.IDSTUDENT, PROGRESS.NOTE from PROGRESS
join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT


--task7
use MyBase_T
--7.1
go
declare LALL cursor local for select * from Телепередачи

--7.2
go
declare LALLocal cursor local for select * from Телепередачи
declare LALGlobal cursor for select * from Телепередачи

--7.3
go
declare LALLStatic cursor static local for select * from Телепередачи
declare LALLDynamic cursor static local for select * from Телепередачи

--7.4
go
declare LALL cursor local for select Название_передачи from Телепередачи

declare @name nvarchar(50);
open LALL
fetch LALL into @name;
print @name;
fetch next from LALL into @name;
print @name;
fetch absolute 2 from LALL into @name;
print @name;
fetch absolute -5 from LALL into @name;
print @name;
fetch relative 2 from LALL into @name;
print @name;
fetch relative -4 from LALL into @name;
close LALL;

--7.5
go
declare LALL cursor local for select Вид_рекламы from Заказы
declare @rating nvarchar(50)
open LALL
fetch LALL into @rating;
if @rating like 'Армия'
delete Заказы where current of LALL
while @@FETCH_STATUS = 0
if @rating like 'Армия'
delete Заказы where current of LALL


