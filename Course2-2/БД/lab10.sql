--task1
use UNIVER
exec sp_helpindex 'AUDITORIUM'
exec sp_helpindex 'AUDITORIUM_TYPE'
exec sp_helpindex 'GROUPS'
exec sp_helpindex 'FACULTY'
exec sp_helpindex 'PROFESSION'
exec sp_helpindex 'PULPIT'
exec sp_helpindex 'PROGRESS'
exec sp_helpindex 'STUDENT'
exec sp_helpindex 'SUBJECT'
exec sp_helpindex 'TEACHER'

create table #temp(
i int,
c char(3)
)
declare @i int = 0;
while @i<2000
begin
	insert into #temp values (@i, cast(@i as char(4)));
	set @i = @i + 1;
end
select * from #temp where i between 400 and 600
create clustered index #TEMP on #temp(i)
select * from #temp where i between 400 and 600

drop table #temp
--task2
go
CREATE table #EX
(    TKEY int, 
      CC int identity(1, 1),
      TF varchar(100)
);

  set nocount on;           
  declare @i int = 0;
  while   @i < 20000       
  begin
       INSERT #EX(TKEY, TF) values(floor(30000*RAND()), replicate('строка ', 10));
        set @i = @i + 1; 
  end;
  SELECT count(*)[количество строк] from #EX;
  SELECT * from #EX

  CREATE index #EX_NONCLU on #EX(TKEY, CC)
  SELECT * from  #EX where  TKEY > 1500 and  CC < 4500;  
  SELECT * from  #EX order by  TKEY, CC
  SELECT * from  #EX where  TKEY = 556 and  CC > 3
  drop index #EX_NONCLU  on #EX

--task3
go
create index #EX_Polrytie on #EX(TKEY)include(CC)
select CC from #EX where TKEY>1500


--task4
go
CREATE  index #EX_WHERE on #EX(TKEY) where (TKEY>=15000 and TKEY < 20000);  
SELECT TKEY from  #EX where TKEY between 5000 and 19999; 
SELECT TKEY from  #EX where TKEY>15000 and  TKEY < 20000  
SELECT TKEY from  #EX where TKEY=17000

--task5
SELECT name [Индекс], avg_fragmentation_in_percent [Фрагментация (%)]
FROM sys.dm_db_index_physical_stats(DB_ID(N'TEMPDB'), 
OBJECT_ID(N'#EX'), NULL, NULL, NULL) ss  JOIN sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id  WHERE name is not null;

INSERT top(10000) #EX(TKEY, TF) select TKEY, TF from #EX;

ALTER index #EX_Polrytie on #EX reorganize;

ALTER index #EX_WHERE on #EX rebuild with (online = off);


--task6
go
create index #EX_FRAGMENT on #EX(TKEY) with (fillfactor = 65)

INSERT top(50) percent INTO #EX(TKEY, TF) 
SELECT TKEY, TF  FROM #EX;



  drop table #EX


  --task7
  use MyBase_T
--7.1 выполенено (на PK всегда создается кластеризированный индекс)

--7.2
create index #OnName on Телепередачи(Название_передачи, Рейтинг)
select * from Телепередачи where Рейтинг = 3.9

--7.3
create index #IncludePrice on Телепередачи(Рейтинг) include (Стоимость_в_минуту)
drop index #IncludePrice on Телепередачи
select Стоимость_в_минуту from Телепередачи where Рейтинг = 3.9

--7.4
create index #FilteredRating on Телепередачи(Рейтинг) where (Рейтинг > 3.5)
select * from Телепередачи where Рейтинг>2
drop index #FilteredRating on Телепередачи

--7.5
SELECT name [Индекс], avg_fragmentation_in_percent [Фрагментация (%)]
FROM sys.dm_db_index_physical_stats(DB_ID(N'MyBase_T'), 
OBJECT_ID(N'#EX'), NULL, NULL, NULL) ss  JOIN sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id  WHERE name is not null;

alter index #FilteredRating on Телепередачи reorganize;
alter index #OnName on Телепередачи rebuild with (online = off)

--7.6
create index #FILLFACTOREDIndex on Заказы(Вид_рекламы, Длительность_в_минутах) with (fillfactor = 80)