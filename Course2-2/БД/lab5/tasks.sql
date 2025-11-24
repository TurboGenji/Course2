use UNIVER

--task1
select FACULTY.FACULTY_NAME, PULPIT.PULPIT_NAME, PROFESSION.PROFESSION_NAME, PROFESSION.QUALIFICATION
from FACULTY, PULPIT, PROFESSION
where FACULTY.FACULTY = PULPIT.FACULTY and PROFESSION.FACULTY = FACULTY.FACULTY
and 
PROFESSION_NAME in (select PROFESSION.PROFESSION_NAME
from PROFESSION 
where (PROFESSION.PROFESSION_NAME like '%технология%') or (PROFESSION.PROFESSION_NAME like '%технологии%'))

--task2

select FACULTY.FACULTY_NAME, PULPIT.PULPIT_NAME, PROFESSION.PROFESSION_NAME, PROFESSION.QUALIFICATION
from FACULTY inner join PULPIT on FACULTY.FACULTY = PULPIT.FACULTY
inner join PROFESSION on
PROFESSION.FACULTY = FACULTY.FACULTY
and 
PROFESSION.PROFESSION_NAME in (select PROFESSION.PROFESSION_NAME
from PROFESSION
where (PROFESSION.PROFESSION_NAME like '%технология%') or (PROFESSION.PROFESSION_NAME like '%технологии%'))

--task3

select FACULTY.FACULTY_NAME, PULPIT.PULPIT_NAME, PROFESSION.PROFESSION_NAME, PROFESSION.QUALIFICATION
from FACULTY 
inner join PULPIT on FACULTY.FACULTY = PULPIT.FACULTY 
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
and (PROFESSION.PROFESSION_NAME like '%технология%' or PROFESSION.PROFESSION_NAME like '%технологии%')

--task4

select AUDITORIUM_TYPE.AUDITORIUM_TYPENAME, AUDITORIUM.AUDITORIUM_CAPACITY 
from AUDITORIUM right join AUDITORIUM_TYPE on AUDITORIUM.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE

select AUDITORIUM_TYPE.AUDITORIUM_TYPENAME, a.AUDITORIUM_CAPACITY
from AUDITORIUM a
right join AUDITORIUM_TYPE on a.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE
where AUDITORIUM_CAPACITY = (
select top(1) aa.AUDITORIUM_CAPACITY
from AUDITORIUM aa 
where aa.AUDITORIUM_TYPE = a.AUDITORIUM_TYPE
order by aa.AUDITORIUM_CAPACITY desc)

--task5

select count(*) from
FACULTY full join PULPIT on FACULTY.FACULTY = PULPIT.FACULTY

select count(*) from PULPIT

select FACULTY.FACULTY_NAME
from FACULTY 
where not exists (select * from PULPIT
where PULPIT.FACULTY = FACULTY.FACULTY
)

--task6

select top 1
(select avg(PROGRESS.NOTE) from PROGRESS
where PROGRESS.SUBJECT like 'ОАиП')[ОАиП],
(select avg(PROGRESS.NOTE) from PROGRESS
where PROGRESS.SUBJECT like 'БД')[БД],
(select avg(PROGRESS.NOTE) from PROGRESS
where PROGRESS.SUBJECT like 'СУБД')[СУБД]
from PROGRESS

--task7

select * from AUDITORIUM
where AUDITORIUM.AUDITORIUM_CAPACITY > ALL(
select AUDITORIUM.AUDITORIUM_CAPACITY from AUDITORIUM
where AUDITORIUM.AUDITORIUM_CAPACITY <= 15
)

--task8

select * from AUDITORIUM
where AUDITORIUM.AUDITORIUM_CAPACITY = ANY(
select AUDITORIUM.AUDITORIUM_CAPACITY from AUDITORIUM
where AUDITORIUM.AUDITORIUM_CAPACITY = 60
)


--task9
use T_MyBaseRestored;


--9.1
select * from Заказчики, Заказы
where Заказчики.Название_фирмы_заказчика = Заказы.Название_фирмы_заказчика
and Заказы.Длительность_в_минутах in (
select Заказы.Длительность_в_минутах from Заказы
where Заказы.Длительность_в_минутах < 2)
--9.3
select * from Заказчики inner join Заказы on Заказы.Название_фирмы_заказчика = Заказчики.Название_фирмы_заказчика
where Заказы.Длительность_в_минутах < 2;


--9.4
select * from Телепередачи a
where a.Стоимость_в_минутах = (
select top(1) aa.Стоимость_в_минутах from Телепередачи aa 
where aa.Рейтинг = a.Рейтинг
order by aa.Стоимость_в_минутах desc
)
order by a.Рейтинг desc

--9.5
select count(*) from Заказчики
where not exists (select * from Заказы
where Заказы.Название_фирмы_заказчика = Заказчики.Название_фирмы_заказчика)

--9.6
select top 1
(select avg(Телепередачи.Стоимость_в_минутах) from Телепередачи where Телепередачи.Рейтинг = 4.6)[4.6],
(select avg(Телепередачи.Стоимость_в_минутах) from Телепередачи where Телепередачи.Рейтинг = 4.3)[4.3]
from Телепередачи

--9.7

select * from Телепередачи 
where Стоимость_в_минутах < ALL (
select Стоимость_в_минутах from Телепередачи 
where Стоимость_в_минутах = 19
)

--9.8
select * from Телепередачи
where Стоимость_в_минутах < ANY (
select Стоимость_в_минутах from Телепередачи
where Стоимость_в_минутах > 20 and Стоимость_в_минутах < 40)
order by Стоимость_в_минутах desc