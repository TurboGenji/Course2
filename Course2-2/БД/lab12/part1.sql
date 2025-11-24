if exists(select * from  SYS.OBJECTS        -- таблица X есть?
	            where OBJECT_ID= object_id(N'DBO.temp') )
drop table temp;


go
set implicit_transactions on
create table temp (
i int,
c char
)
declare @flag char = 'r'
insert into temp
values (1, '1')
insert into temp
values (2, '2')
if @flag = 'c'
commit
else
rollback

set implicit_transactions off
--task2

drop table temp;

go 
begin try
	begin tran
		create table temp(
		i int primary key,
		c char)
		insert into temp
		values (1, '1')
		insert into temp
		values (1, '2')
		commit tran
end try
begin catch
print 'Your computer is virused'
end catch


--task3
drop table temp;
go
use UNIVER
create table temp(
i int,
c char
)
begin try
	begin tran
		declare @point varchar(32);
		insert temp values (2, '2');
		set @point = 'point1'; save tran @point;
		insert temp values (8, '8');
	commit
end try
begin catch
	rollback tran @point;
	commit;
end catch



--task4
set transaction isolation level READ UNCOMMITTED 
	begin transaction 
	select @@SPID, 'Элемент' 'результат', * from temp 
	waitfor delay '00:00:10'                                       
	select * from temp 
	commit; 


--task5
set transaction isolation level READ COMMITTED 
	begin transaction 
	select @@SPID, 'Элемент' 'результат', * from temp 
	 --run an. trans.                    
	 	waitfor delay '00:00:05'                                       

	select @@SPID, 'Элеменёт'  'результат', * from temp
	commit; 

--task6

select * from temp
set transaction isolation level REPEATABLE READ
	select * from temp;
	begin transaction 
	select * from temp
	waitfor delay '00:00:05'
	 --hold           
	select * from temp
	--end an. trans.
	commit;
	select * from temp

--task7
set transaction isolation level SERIALIZABLE 
	begin transaction 
	select * from temp
		waitfor delay '00:00:05'

	--hold
	select * from temp
		waitfor delay '00:00:05'

	--end
	commit; 



--task8
begin tran
	select * from temp
	insert temp values (4, '3');
	print @@TRANCOUNT;
	begin tran
		insert temp values (5, '5');
		print @@TRANCOUNT
	commit
	
rollback
select * from temp

--task9
--9.1
Use MyBase_T

set implicit_transactions on
insert Телепередачи values ('Лол', 1, 100);
rollback
select * from Телепередачи

--9.2
begin try
	begin tran
		insert Телепередачи values ('Лол', 1, 100);
		insert Телепередачи values ('Лол', 1, 100);
	commit
end try
begin catch
	print 'Error'
end catch

--9.3
go
begin try
	begin tran
		declare @point varchar(32);
		insert Телепередачи values ('Лол', 1, 100);
		set @point = 'point1'; save tran @point;
		insert Телепередачи values ('Лол', 1, 100);
	commit
end try
begin catch
	rollback tran @point;
	commit;
end catch


--9.4
set transaction isolation level Read uncommited

begin tran
	select * from Телепередачи

	select * from Телепередачи

