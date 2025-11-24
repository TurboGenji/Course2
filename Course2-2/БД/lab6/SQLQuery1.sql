use UNIVER;


--task 1+2 (2 повторяет 1 слово в слово)
select max(AUDITORIUM.AUDITORIUM_CAPACITY)[Maximum], 
avg(AUDITORIUM_CAPACITY)[Average], 
min(AUDITORIUM_CAPACITY)[Minimum], 
sum(AUDITORIUM_CAPACITY)[Summarize], AUDITORIUM_TYPENAME 
from AUDITORIUM inner join AUDITORIUM_TYPE on AUDITORIUM.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE
group by AUDITORIUM_TYPENAME
go
--task 3
select *
from (
select case
when NOTE between 1 and 4 then 'Не сдал'
when NOTE between 4 and 7 then 'Плохо сдал'
else 'Хорошо сдал'
end [Сдача],
STUDENT.NAME
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
group by case
when NOTE between 1 and 4 then 'Не сдал'
when NOTE between 4 and 7 then 'Плохо сдал'
else 'Хорошо сдал'
end,
STUDENT.NAME
) as T
order by case [Сдача]
when 'Хорошо сдал' then 3
when 'Плохо сдал' then 2
when 'Не сдал' then 1
else 0
end
go
--task 4
select FACULTY.FACULTY_NAME[Факультет], PROFESSION.PROFESSION_NAME[Специальность], round(avg(cast(PROGRESS.NOTE as float(4))),2)[Средняя оценка]
from PROGRESS 
inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on GROUPS.PROFESSION = PROFESSION.PROFESSION
group by
FACULTY.FACULTY_NAME,
PROFESSION.PROFESSION_NAME
go
--task 5
select FACULTY.FACULTY_NAME[Факультет], PROFESSION.PROFESSION_NAME[Специальность], round(avg(cast(PROGRESS.NOTE as float(4))),2)[Средняя оценка]
from PROGRESS 
inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on GROUPS.PROFESSION = PROFESSION.PROFESSION
where PROGRESS.SUBJECT like 'БД' or PROGRESS.SUBJECT like 'ОАиП'
group by
FACULTY.FACULTY_NAME,
PROFESSION.PROFESSION_NAME
go
--task 6
select FACULTY.FACULTY_NAME[Факультет], PROFESSION.PROFESSION_NAME[Специальность], round(avg(cast(PROGRESS.NOTE as float(4))),2)[Средняя оценка]
from PROGRESS 
inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on GROUPS.PROFESSION = PROFESSION.PROFESSION
where FACULTY.FACULTY_NAME like 'Технология органических веществ'
group by 
FACULTY.FACULTY_NAME,
PROFESSION.PROFESSION_NAME
go
--task 7
select PROGRESS.SUBJECT, PROGRESS.IDSTUDENT, PROGRESS.NOTE from PROGRESS
order by PROGRESS.SUBJECT, PROGRESS.NOTE desc

select PROGRESS.SUBJECT, count(PROGRESS.IDSTUDENT)[Количество студентов]
from PROGRESS
group by PROGRESS.SUBJECT, PROGRESS.NOTE
having PROGRESS.NOTE = 8 or PROGRESS.NOTE = 9
--task 8
go
--8.1-2
use MyBase_T
select max(Телепередачи.Стоимость_в_минуту)[max],
avg(Телепередачи.Стоимость_в_минуту)[avg],
min(Телепередачи.Стоимость_в_минуту)[min],
sum(Телепередачи.Стоимость_в_минуту)[sum],
Телепередачи.Рейтинг
from Телепередачи
group by 
Телепередачи.Рейтинг
go
--8.3
select *
from
(select case 
when Длительность_в_минутах = 1 then 'Популярный'
when Длительность_в_минутах = 2 then 'Набирающий'
when Длительность_в_минутах = 3 then 'Ноунейм'
else 'Странный'
end [Длительность], Название_фирмы_заказчика
from Заказы) as T
order by case [Длительность]
when 'Популярный' then 3
when 'Набирающий' then 2
when 'Ноунейм' then 1
else 0
end desc
go
--8.4
select Заказчики.Название_фирмы_заказчика, round(avg(cast(Заказы.Длительность_в_минутах as real)),2)[Длительность рекламы]
from Заказчики left join Заказы on Заказы.Название_фирмы_заказчика = Заказчики.Название_фирмы_заказчика
group by Заказчики.Название_фирмы_заказчика
go
--8.5
select Заказчики.Название_фирмы_заказчика, round(avg(cast(Заказы.Длительность_в_минутах as real)),2)[Длительность рекламы]
from Заказчики left join Заказы on Заказы.Название_фирмы_заказчика = Заказчики.Название_фирмы_заказчика
where Заказы.Наименование_передачи like 'Ералаш' or Заказы.Наименование_передачи like 'ТехОбзор'
group by Заказчики.Название_фирмы_заказчика
order by [Длительность рекламы] desc;
go
--8.6
select Заказчики.Название_фирмы_заказчика, round(avg(cast(Заказы.Длительность_в_минутах as real)),2)[Длительность рекламы]
from Заказчики left join Заказы on Заказы.Название_фирмы_заказчика = Заказчики.Название_фирмы_заказчика
where Заказчики.Название_фирмы_заказчика like 'AnimeFest'
group by Заказчики.Название_фирмы_заказчика
order by [Длительность рекламы] desc;
go

--8.7
select Заказы.Вид_рекламы, COUNT(Заказы.Название_фирмы_заказчика)[Количество заказчиков] from Заказы
group by Заказы.Вид_рекламы, Заказы.Длительность_в_минутах
having Длительность_в_минутах > 0 and Длительность_в_минутах <= 2