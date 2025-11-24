use UNIVER;

select *
from PULPIT FULL outer join TEACHER on PULPIT.PULPIT = TEACHER.PULPIT

select count(*)[Пустые]
from PULPIT FULL outer join TEACHER on PULPIT.PULPIT = TEACHER.PULPIT
where TEACHER is NULL