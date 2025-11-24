use UNIVER

--task4-5
begin transaction 
	select @@SPID
	insert temp values (4, '1'); 
	insert temp values (5, '3');
	commit;

--task6
begin tran
	update temp set c = 'z' where i = 6

	commit;
	delete temp where i = 4 or i = 5


--task7
delete temp where i = 6
begin transaction
insert temp values (6, '4')
insert temp values (6, '5')
	commit
select * from temp;