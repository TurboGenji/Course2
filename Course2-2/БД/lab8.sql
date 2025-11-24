--task1
use UNIVER
go
create view [Преподаватели] 
as select * from TEACHER
go
--task2
create view [Количество кафедр]
as select FACULTY.FACULTY, count(PULPIT.FACULTY)[Количество кафедр]
from FACULTY join PULPIT on FACULTY.FACULTY = PULPIT.FACULTY
group by FACULTY.FACULTY

go
--task3
create view [Лекционные аудитории]
as select AUDITORIUM.AUDITORIUM, AUDITORIUM_NAME from AUDITORIUM
where AUDITORIUM.AUDITORIUM_TYPE like 'ЛК'
go
drop view [Лекционные аудитории]
--task4
go
create view [Лекционные_аудитории]
as select AUDITORIUM, AUDITORIUM_TYPE, AUDITORIUM_NAME from AUDITORIUM
where AUDITORIUM.AUDITORIUM_TYPE = 'ЛК' with check option
go
drop view [Лекционные_аудитории]

go
insert [Лекционные_аудитории] (AUDITORIUM, AUDITORIUM_TYPE, AUDITORIUM_NAME) values ('316-2s','ЛК', '316-2')
insert [Лекционные_аудитории] (AUDITORIUM, AUDITORIUM_TYPE, AUDITORIUM_NAME) values ('226-1s', 'ЛК-К', '226-1')

delete AUDITORIUM where AUDITORIUM like '%s%'

go
--task5
create view [Дисциплины]
as select top(10) * from SUBJECT
order by SUBJECT.SUBJECT_NAME

go
drop view [Дисциплины]
go
--task6
alter view [Количество кафедр] with schemabinding
as select FAC.FACULTY, count(PUL.FACULTY)[Количество кафедр]
from dbo.FACULTY FAC join dbo.PULPIT PUL on FAC.FACULTY = PUL.FACULTY
group by FAC.FACULTY

go
drop view [Количество кафедр]


--task7
--7.1
use MyBase_T
go
create view [Передачи]
as select * from Телепередачи

--7.2
go
create view [Активныые фирмы]
as select Заказы.Название_фирмы_заказчика from Заказы
join Заказчики on Заказы.Название_фирмы_заказчика = Заказчики.Название_фирмы_заказчика

--7.3
go
create view [Короткие рекламы]
as select * from Заказы
where Длительность_в_минутах = 1

go
--7.4
create view [Длинные рекламы]
as select * from Заказы
where Длительность_в_минутах = 3 with check option


--7.5
go
create view [Топ 5 телепередач]
as select top 5 * from Телепередачи
order by Рейтинг

go
--7.6
alter view [Активные фирмы] with schemabinding
as select firm.Название_фирмы_заказчика from dbo.Заказы zk 
join dbo.Заказчики firm on zk.Название_фирмы_заказчика = firm.Название_фирмы_заказчика