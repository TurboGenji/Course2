using DAL003;
using System.Data;
using System.Runtime.CompilerServices;

Repository.JSONFileName = "Celebrities.json";
using (Repository repository = new Repository())
{
    foreach (Celebrity celebrity in repository.getAllCelebrities())
    {
        Console.WriteLine($"ID = {celebrity.Id}, First Name = {celebrity.Firstname}, Surname = {celebrity.Surname}, Photo Path = {celebrity.PhotoPath}");
    }
    Celebrity? celebrity1 = repository.GetCelebrityById(1);
    if (celebrity1 != null)
    {
        Console.WriteLine($"ID = {celebrity1.Id}, First Name = {celebrity1.Firstname}, Surname = {celebrity1.Surname}, Photo Path = {celebrity1.PhotoPath}");
    }
    Celebrity? celebrity2 = repository.GetCelebrityById(8);
    if ( celebrity2 != null )
    {
        Console.WriteLine($"ID = {celebrity2.Id}, First Name = {celebrity2.Firstname}, Surname = {celebrity2.Surname}, Photo Path = {celebrity2.PhotoPath}");
    }
    else
    {
        Console.WriteLine("Not found 8");
    }
    foreach(Celebrity celebrity in repository.GetCelebritiesBySurname("Chomsky"))
    {
        Console.WriteLine($"ID = {celebrity.Id}, First Name = {celebrity.Firstname}, Surname = {celebrity.Surname}, Photo Path = {celebrity.PhotoPath}");
    }
    foreach (Celebrity celebrity in repository.GetCelebritiesBySurname("XXXX"))
    {
        Console.WriteLine($"ID = {celebrity.Id}, First Name = {celebrity.Firstname}, Surname = {celebrity.Surname}, Photo Path = {celebrity.PhotoPath}");
    }
    Console.WriteLine($"PhotoPathById = {repository.GetPhotoPathById(1)}");
    Console.WriteLine($"PhotoPathById = {repository.GetPhotoPathById(8)}");
}