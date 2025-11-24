--LAB 7
--TASK1
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ТОВ'
group by rollup (FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME)

--TASK2
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ТОВ'
group by cube (FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME)

--TASK3
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ТОВ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME
union
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ХТиТ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME

select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ТОВ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME
union all
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ХТиТ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME

--TASK4
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ТОВ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME
intersect
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ХТиТ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME

--TASK5
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ТОВ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME
except
select FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME, round(avg(PROGRESS.NOTE),2)[AVG Note]
from PROGRESS inner join STUDENT on STUDENT.IDSTUDENT = PROGRESS.IDSTUDENT
inner join GROUPS on GROUPS.IDGROUP = STUDENT.IDGROUP
inner join FACULTY on GROUPS.FACULTY = FACULTY.FACULTY
inner join PROFESSION on PROFESSION.FACULTY = FACULTY.FACULTY
inner join SUBJECT on SUBJECT.SUBJECT = PROGRESS.SUBJECT
where FACULTY.FACULTY like 'ХТиТ'
group by FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, SUBJECT.SUBJECT_NAME

--TASK6

--6.1
use MyBase_T
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг 
from Заказы inner join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
group by rollup (Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг)

--6.2
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг 
from Заказы inner join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
group by cube (Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг)

--6.3
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах > 0 and Заказы.Длительность_в_минутах <=2
union
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах >=2 and Заказы.Длительность_в_минутах <= 3


select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах > 0 and Заказы.Длительность_в_минутах <=2
union all
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах >=2 and Заказы.Длительность_в_минутах <= 3


select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах > 0 and Заказы.Длительность_в_минутах <=2
intersect
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах >=2 and Заказы.Длительность_в_минутах <= 3


select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах > 0 and Заказы.Длительность_в_минутах <=2
except
select Заказы.Название_фирмы_заказчика, Телепередачи.Рейтинг
from Заказы join Телепередачи on Заказы.Наименование_передачи = Телепередачи.Название_передачи
where Заказы.Длительность_в_минутах >=2 and Заказы.Длительность_в_минутах <= 3