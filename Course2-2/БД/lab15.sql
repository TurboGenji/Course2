use UNIVER
--task1
create table TR_AUDIT (
ID int identity,
STMT varchar(20) check
(STMT in ('INS', 'DEL', 'UPD')),
TRNAME varchar(50),
CC varchar(300)
)

go
create trigger TR_TEACHER_INS on TEACHER after INSERT
as declare @t varchar(30), @name varchar(100), @g varchar(2), @p varchar(20)
set @t = (select TEACHER from inserted)
set @name = (select TEACHER_NAME from inserted)
set @g = (select GENDER from inserted)
set @p = (select PULPIT from inserted)
declare @res varchar(300) = @t + ' ' + @name + ' ' + @g + ' ' + @p;
insert into TR_AUDIT values ('INS', 'TR_TEACHER_INS', @res)
return

insert TEACHER values ('ТАС', 'Терехович Алексей Сергеевич', 'ж', 'ИСиТ')
delete TEACHER where TEACHER = 'ТАС'
select * from TR_AUDIT
go
--task2
create trigger TR_TEACHER_DEL on TEACHER after DELETE
as declare @t varchar(30), @name varchar(100), @g varchar(2), @p varchar(20)
set @t = (select TEACHER from deleted)
set @name = (select TEACHER_NAME from deleted)
set @g = (select GENDER from deleted)
set @p = (select PULPIT from deleted)
declare @res varchar(300) = @t + ' ' + @name + ' ' + @g + ' ' + @p;
insert into TR_AUDIT values ('DEL', 'TR_TEACHER_INS', @res)
return

go
--task3
create trigger TR_TEACHER_UPD on TEACHER after UPDATE
as declare @t varchar(30), @name varchar(100), @g varchar(2), @p varchar(20)
set @t = (select TEACHER from inserted)
set @name = (select TEACHER_NAME from inserted)
set @g = (select GENDER from inserted)
set @p = (select PULPIT from inserted)
declare @res varchar(300) = @t + ' ' + @name + ' ' + @g + ' ' + @p;
insert into TR_AUDIT values ('UPD', 'TR_TEACHER_INS', @res)
return

update TEACHER set TEACHER_NAME = 'Аянами Рей', PULPIT = 'ФИТ' where TEACHER = 'ТАС'

--task4
go
create trigger TR_TEACHER on TEACHER after insert, delete, update
as
declare @ins int = (select count(*) from inserted),
@deleted int = (select count(*) from deleted)
declare @t varchar(30), @name varchar(100), @g varchar(2), @p varchar(20), @res varchar(300)
if @ins > 0 and @deleted = 0
begin 
set @t = (select TEACHER from inserted)
set @name = (select TEACHER_NAME from inserted)
set @g = (select GENDER from inserted)
set @p = (select PULPIT from inserted)
set @res = @t + ' ' + @name + ' ' + @g + ' ' + @p;
insert into TR_AUDIT values ('INS', 'TR_TEACHER_INS', @res)
end
if @ins = 0 and @deleted > 0
begin
set @t = (select TEACHER from deleted)
set @name = (select TEACHER_NAME from deleted)
set @g = (select GENDER from deleted)
set @p = (select PULPIT from deleted)
set @res = @t + ' ' + @name + ' ' + @g + ' ' + @p;
insert into TR_AUDIT values ('DEL', 'TR_TEACHER_INS', @res)
return
end
if @ins = 0 and @deleted = 0
begin
set @t = (select TEACHER from inserted)
set @name = (select TEACHER_NAME from inserted)
set @g = (select GENDER from inserted)
set @p = (select PULPIT from inserted)
set @res = @t + ' ' + @name + ' ' + @g + ' ' + @p;
insert into TR_AUDIT values ('UPD', 'TR_TEACHER_INS', @res)
return
end


--task5
insert TEACHER values ('ТАС', 'Терехович Алексей Сергеевич', 'м', 'ФИТ')
select * from TR_AUDIT


--task6
go
create trigger TR_TEACHER_DEL1 on TEACHER after DELETE
as
insert TR_AUDIT values ('DEL', 'TR_TEACHER_DEL1', '')
return

go
create trigger TR_TEACHER_DEL2 on TEACHER after DELETE
as
insert TR_AUDIT values ('DEL', 'TR_TEACHER_DEL2', '')
return

go
create trigger TR_TEACHER_DEL3 on TEACHER after DELETE
as
insert TR_AUDIT values ('DEL', 'TR_TEACHER_DEL3', '')
return

select t.name, e.type_desc 
         from sys.triggers  t join  sys.trigger_events e  
                  on t.object_id = e.object_id  
                            where OBJECT_NAME(t.parent_id) = 'TEACHER' and 
	                                                                        e.type_desc = 'DELETE' ;  

exec sp_settriggerorder @triggername = 'TR_TEACHER_DEL3', @order = 'first', @stmttype = 'DELETE'
exec sp_settriggerorder @triggername = 'TR_TEACHER_DEL2', @order = 'last', @stmttype = 'DELETE'

--task7
go
create trigger TR_TEACHER_ONLYMALET on TEACHER after INSERT
as
declare @d varchar(2) = (select GENDER from inserted)
if @d != 'м'
begin
raiserror('Разрешено добавление только мужчин', 10, 1);
rollback
end

--task8
go
create trigger TR_PULPIT_RESTRICT on PULPIT instead of delete
as
raiserror('Удаление запрещено', 10, 1);
return

select * from PULPIT
delete PULPIT where PULPIT = 'ЛВ'

--task9
go
create trigger TR_UNIVER on database
for DDL_DATABASE_LEVEL_EVENTS as
declare @t varchar(50) =  EVENTDATA().value('(/EVENT_INSANCE/EventType)[1]', 'varchar(50)');
  declare @t1 varchar(50) = EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]', 'varchar(50)');
  declare @t2 varchar(50) = EVENTDATA().value('(/EVENT_INSTANCE/ObjectType)[1]', 'varchar(50)'); 
  if @t1 = 'PULPIT' 
  begin
       print 'Тип события: '+@t;
       print 'Имя объекта: '+@t1;
       print 'Тип объекта: '+@t2;
       raiserror( N'операции с таблицей PULPIT запрещены', 16, 1);  
       rollback;    
   end;


--task10
go
use MyBase_T
go
--10.1
create table TR_AUDIT (
ID int identity,
STMT varchar(20) check
(STMT in ('INS', 'DEL', 'UPD')),
TRNAME varchar(50),
CC varchar(300)
)

go
create trigger TR_TELE_INS on Телепередачи after INSERT
as declare @t varchar(30), @r real, @s real
set @t = (select Название_передачи from inserted)
set @r = (select Рейтинг from inserted)
set @s = (select Стоимость_в_минуту from inserted)
declare @res varchar(300) = @t + ' ' + cast(@r as varchar(30)) + ' ' + cast(@s as varchar(30));
insert into TR_AUDIT values ('INS', 'TR_TELE_INS', @res)
return

--10.2
go
create trigger TR_TELE_DEL on Телепередачи after DELETE
as declare @t varchar(30), @r real, @s real
set @t = (select Название_передачи from deleted)
set @r = (select Рейтинг from deleted)
set @s = (select Стоимость_в_минуту from deleted)
declare @res varchar(300) = @t + ' ' + cast(@r as varchar(30)) + ' ' + cast(@s as varchar(30));
insert into TR_AUDIT values ('DEL', 'TR_TELE_DEL', @res)
return

--10.3
go
create trigger TR_TELE_UPD on Телепередачи after UPDATE
as declare @t varchar(30), @r real, @s real
set @t = (select Название_передачи from inserted)
set @r = (select Рейтинг from inserted)
set @s = (select Стоимость_в_минуту from inserted)
declare @res varchar(300) = @t + ' ' + cast(@r as varchar(30)) + ' ' + cast(@s as varchar(30));
insert into TR_AUDIT values ('UPD', 'TR_TELE_UPD', @res)
return

--10.4
go
create trigger TR_TELE on Телепередачи after insert, delete, update
as
declare @ins int = (select count(*) from inserted), @del int = (select count(*) from deleted);
declare @t varchar(30), @r real, @s real, @res varchar(300)
if @ins > 0 and @del = 0
set @t = (select Название_передачи from inserted)
set @r = (select Рейтинг from inserted)
set @s = (select Стоимость_в_минуту from inserted)
set @res = @t + ' ' + cast(@r as varchar(30)) + ' ' + cast(@s as varchar(30));
insert into TR_AUDIT values ('INS', 'TR_TELE', @res)
return
if @ins = 0 and @del > 0
set @t = (select Название_передачи from deleted)
set @r = (select Рейтинг from deleted)
set @s = (select Стоимость_в_минуту from deleted)
set @res = @t + ' ' + cast(@r as varchar(30)) + ' ' + cast(@s as varchar(30));
insert into TR_AUDIT values ('DEl', 'TR_TELE', @res)
return
if @ins = 0 and @del = 0
set @t = (select Название_передачи from inserted)
set @r = (select Рейтинг from inserted)
set @s = (select Стоимость_в_минуту from inserted)
set @res = @t + ' ' + cast(@r as varchar(30)) + ' ' + cast(@s as varchar(30));
insert into TR_AUDIT values ('UPD', 'TR_TELE', @res)
return


--10.5
insert Телепередачи values 
('Вайолет Эвергарден', 10, 100)

--10.6
go
create trigger TR_TELE_DEL1 on Телепередачи after DELETE
as
insert TR_AUDIT values ('DEL', 'TR_TELE_DEL1', '')
return

go
create trigger TR_TELE_DEL2 on Телепередачи after DELETE
as
insert TR_AUDIT values ('DEL', 'TR_TELE_DEL2', '')
return

go
create trigger TR_TELE_DEL3 on Телепередачи after DELETE
as
insert TR_AUDIT values ('DEL', 'TR_TELE_DEL3', '')
return

select t.name, e.type_desc 
         from sys.triggers  t join  sys.trigger_events e  
                  on t.object_id = e.object_id  
                            where OBJECT_NAME(t.parent_id) = 'Телеперадчи' and 
	                                                                        e.type_desc = 'DELETE' ;
																			
exec sp_settriggerorder @triggername = 'TR_TELE_DEL3', @order = 'first', @stmttype = 'DELETE'
exec sp_settriggerorder @triggername = 'TR_TELE_DEL2', @order = 'last', @stmttype = 'DELETE'

--10.7
go
create trigger TR_TELE_TOOGOOD on Телепередачи after INSERT
as
if (select Название_передачи from inserted) like 'Вайлотел Эвергарден'
begin
raiserror('Это слишком хорошо для нашего канала', 10, 1)
rollback
end

--10.8
go
create trigger TR_TELE_RESTRICTION on Телепередачи instead of DELETE
as
raiserror('КУДА?! Не позволю! Источник: TR_TELE_RESTRICTION trigger', 10, 1)
return

--10.9
go
create trigger TR_MyBaseT on database
for DDL_DATABASE_LEVEL_EVENTS as
declare @t varchar(50) =  EVENTDATA().value('(/EVENT_INSANCE/EventType)[1]', 'varchar(50)');
  declare @t1 varchar(50) = EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]', 'varchar(50)');
  declare @t2 varchar(50) = EVENTDATA().value('(/EVENT_INSTANCE/ObjectType)[1]', 'varchar(50)'); 
  if @t1 = 'Заказчики' 
  begin
       print 'Тип события: '+@t;
       print 'Имя объекта: '+@t1;
       print 'Тип объекта: '+@t2;
       raiserror( N'операции с таблицей Заказчики запрещены', 16, 1);  
       rollback;    
   end;