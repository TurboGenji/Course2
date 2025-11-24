use OOPCourse;
select * from Users;
delete Users;
select * from Users;
insert into Users (Name, Password, Role)
values
('admin', '2Ale0X0e0Y6', 1),
('TestUser', '', 0),
('TestUser2', '1', 0)
select * from Users;