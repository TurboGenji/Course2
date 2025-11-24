use UNIVER
--task1
go
create procedure PSUBJECT 
as
begin
	return (select count(*) from SUBJECT);
end
declare @k int;
exec @k = PSUBJECT;
print @k;

--task2
go
alter procedure PSUBJECT @p nvarchar(20) = null, @c int output
as
begin
	return (select count(*) from SUBJECT
	where SUBJECT.PULPIT = @p)
end
declare @k int, @r int = 0;
exec @k = PSUBJECT @p ='ИСиТ', @c = @r output;
print @k

--task3
go
alter procedure PSUBJECT @p nvarchar(20) = null
as
begin
	select * from SUBJECT where PULPIT = @p
end
create table #SUBJECT(
SUBJECT char(10) primary key not null,
SUBJECT_NAME varchar(100),
PULPIT char(20)
)
declare @k int = 0;

insert #SUBJECT exec PSUBJECT @p = 'ИСиТ'
select * from #SUBJECT

--task4
go
create procedure PAUDITORIUM_INSERT @a char(20), @n varchar(50), @c int = 0, @t char(10)
as
begin
begin try
	insert AUDITORIUM values
	(@a, @n, @c, @t)
	return 0
end try
begin catch
	print 'Номер ошибки: ' + cast(error_number() as varchar(6));
	print 'Сообщение: ' + error_message();
	print 'Уровень: ' + cast(error_severity() as varchar(6));
	print 'Метка: ' + cast(error_state() as varchar(8));
	print 'Номер строки: ' + cast(error_line() as varchar(8));
	if ERROR_PROCEDURE() is not null
	print 'Имя процедуры: ' + error_procedure();
	return -1;
end catch
end
select * from AUDITORIUM
exec PAUDITORIUM_INSERT @a = 'HA', @n = 'HA', @c = 30, @t = 'HA'
exec PAUDITORIUM_INSERT @a = 'HA', @n = 'ЛК', @c = 30, @t = 'HA'

--task5
go
create procedure SUBJECT_REPORT @p varchar(20)
as
begin
begin try
	declare Curs cursor local for
		(select SUBJECT, SUBJECT_NAME from SUBJECT where PULPIT = @p);
	if not exists (select * from SUBJECT where PULPIT = @p)
		raiserror('Некорректный параметр', 11, 1)
	open curs
	declare @a varchar(20), @d varchar(20);
	fetch curs into @a, @d;
	while @@FETCH_STATUS = 0
	begin
		print 'Код: ' + @a;
		print 'Название: ' + @d;
		print '';
		fetch curs into @a, @d
	end
end try
begin catch
	print error_message()
end catch
end

exec SUBJECT_REPORT @p = 'AAAA'


--task6
go
create procedure PAUDITORIUM_INSERTX @a char(20), @n varchar(50), @c int = 0, @t char(10), @tn varchar(50)
as
begin
begin try
set tran isolation level SERIALIZABLE
	begin tran 
	insert AUDITORIUM_TYPE values (@t, @tn)
	insert AUDITORIUM values
	(@a, @n, @c, @t)
	commit
	return 0
end try
begin catch
	print 'Номер ошибки: ' + cast(error_number() as varchar(6));
	print 'Сообщение: ' + error_message();
	print 'Уровень: ' + cast(error_severity() as varchar(6));
	print 'Метка: ' + cast(error_state() as varchar(8));
	print 'Номер строки: ' + cast(error_line() as varchar(8));
	if ERROR_PROCEDURE() is not null
	print 'Имя процедуры: ' + error_procedure();
	return -1;
end catch
end



--task7
go
use MyBase_T;
--7.1
go
create procedure PTELE
as
begin
	return (select count(*) from Телепередачи);
end
declare @k int;
exec @k = PTELE;
print @k;

--7.2
go
alter procedure PTELE @p varchar(20), @c int output
as
begin
	return (select COUNT(*) from Телепередачи where Название_передачи = @p)
end

--7.3

go
alter procedure PTELE @p real
as
begin
	select * from Телепередачи where Рейтинг = @p
end
create table #tele (
Название_передачи nvarchar(20) primary key,
Рейтинг real not null,
Стоимость_в_минуту real not null
)
insert #tele exec PTELE @p = 3.9
select * from #tele

--7.4
go
create procedure PTELE_INSERT @a nvarchar(20), @r real, @s real
as
begin
begin try
	insert Телепередачи values
	(@a, @r, @s)
	return 0
end try
begin catch
	print 'Номер ошибки: ' + cast(error_number() as varchar(6));
	print 'Сообщение: ' + error_message();
	print 'Уровень: ' + cast(error_severity() as varchar(6));
	print 'Метка: ' + cast(error_state() as varchar(8));
	print 'Номер строки: ' + cast(error_line() as varchar(8));
	if ERROR_PROCEDURE() is not null
	print 'Имя процедуры: ' + error_procedure();
	return -1;
end catch
end

--7.5
go
create procedure TELE_REPORT @p varchar(20)
as
begin
begin try
	declare Curs cursor local for
		(select * from Телепередачи where Рейтинг = @p);
	if not exists (select Название_передачи, Стоимость_в_минуту from Телепередачи where Рейтинг = @p)
		raiserror('Некорректный параметр', 11, 1)
	open curs
	declare @a nvarchar(20), @d real;
	fetch curs into @a, @d;
	while @@FETCH_STATUS = 0
	begin
		print 'Имя: ' + @a;
		print 'Стоимость в минуту: ' + @d;
		print '';
		fetch curs into @a, @d
	end
end try
begin catch
	print error_message()
end catch
end