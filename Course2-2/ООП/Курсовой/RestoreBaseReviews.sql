use OOPCourse

delete from Reviews;

insert into Reviews(Id, Username, Item, ParentReviewId, Review, CreateAt)
values (1, 'TestUser', 'Набор дайсов для D&D США', null, 'В целом норм. Играть можно.', '2024-02-02 18:00')