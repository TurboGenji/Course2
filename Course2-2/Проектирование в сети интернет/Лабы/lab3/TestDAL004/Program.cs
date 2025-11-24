using DAL004;

Repository.JSONFileName = "Celebrities.json";
using (Repository repository = new Repository())
{
    void print(string label)
    {
        Console.WriteLine("---- " + label + " ----");
        foreach(Celebrity c in repository.GetAllCelebrities())
        {
            Console.WriteLine($"Id = {c.Id}, Firstname = {c.Firstname}, " +
                $"Surname = {c.Surname}, PhotoPath = {c.PhotoPath}");
        }
    }
    print("start");

    int? testdel1 = repository.AddCelebrity(new Celebrity(8, "TestDel1", "TestDel1", "Photo/TestDel1.jpg"));
    int? testdel2 = repository.AddCelebrity(new Celebrity(9, "TestDel2", "TestDel2", "Photo/TestDel2.jpg"));
    int? testUpd1 = repository.AddCelebrity(new Celebrity(10, "TestUpd1", "TestUpd1", "Photo/TestUpd1.jpg"));
    int? testUpd2 = repository.AddCelebrity(new Celebrity(11, "TestUpd2", "TestUpd2", "Photo/TestUpd2.jpg"));

    repository.SaveChanges();
    print("add 4");

    if (testdel1 != null)
        if (repository.DelCelebrityById((int)testdel1))
            Console.WriteLine($"Deleted {testdel1}");
        else
            Console.WriteLine($"Delete {testdel1} error");
    if (testdel2 != null)
        if (repository.DelCelebrityById((int)testdel2))
            Console.WriteLine($"Deleted {testdel2}");
        else
            Console.WriteLine($"Delete {testdel2} error");
    if (testdel1 != null)
        if (repository.DelCelebrityById((int)testdel1))
            Console.WriteLine($"Deleted {testdel1}");
        else
            Console.WriteLine($"Delete {testdel1} error");
    repository.SaveChanges();
    print("del 2");

    if (testUpd1 != null)
        if (repository.UpdCelebrityById((int)testUpd1, new Celebrity(0, "Updated1", "Updated1", "Photo/Updated1.jpg")) != null)
            Console.WriteLine($"Updated {testUpd1}");
        else Console.WriteLine($"Updated {testUpd1} error");
    if (testUpd2 != null)
        if (repository.UpdCelebrityById((int)testUpd2, new Celebrity(0, "Updated1", "Updated1", "Photo/Updated1.jpg")) != null)
            Console.WriteLine($"Updated {testUpd2}");
        else Console.WriteLine($"Updated {testUpd2} error");
    if (testUpd1 != null)
        if (repository.UpdCelebrityById((int)testUpd1, new Celebrity(0, "Updated1", "Updated1", "Photo/Updated1.jpg")) != null)
            Console.WriteLine($"Updated {testUpd1}");
        else Console.WriteLine($"Updated {testUpd1} error");
    repository.SaveChanges();
    print("updated 2");
}