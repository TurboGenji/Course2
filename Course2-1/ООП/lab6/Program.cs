using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
try
{

    Warman temp2 = new("Alex", 18);
    temp2.Talk();

    Student parmed = new("Alex", 2);
    parmed.Talk();

    StudentOut parmed2 = new("Mat", 3);
    parmed2.Talk();

    Tokar parmed3 = new("Messi", "sleep", 0);
    parmed3.Talk();

    Programmer parmed4 = new("Neptune", 20000, "C#");
    parmed4.Talk();

    Working person = parmed4 as Working;
    person.Talk();

    if (person is Working)
    {
        Console.WriteLine("It's working somehow");
    }
    else Console.WriteLine("Well... It doesn't work as expected");

    Person Lol = new Person("Love");
    (Lol as ITalk).Talk();
    Lol.Talk();

    Console.WriteLine(parmed.ToString());

    Console.WriteLine(parmed4.ToString());

    Person[] arr = { new Programmer("Alex", 18, "C++"), new Tokar("Levi", "girl", 2) };
    foreach (Person p in arr) Printer.IAmPrinting(p);
}
catch (ProgrammerException er)
{
    Console.WriteLine(er.Message);
}
catch (WorkerException er)
{
    Console.WriteLine(er.Message);
}
catch (PersonException er)
{
    Console.WriteLine(er.Message);
}
catch(Exception er)
{
    Console.WriteLine(er.Message);
}
finally
{
    Console.WriteLine("Finally... It's done");
}


try
{
    Programmer parmed4 = new("Neptune", 20000, "HTML");
    parmed4.Talk();
}
catch(ProgrammerException er)
{
    Console.WriteLine(er.Message);
}
catch (WorkerException er)
{
    Console.WriteLine(er.Message);
}
catch (PersonException er)
{
    Console.WriteLine(er.Message);
}
finally
{
    Console.WriteLine("Finally... It's done");
}
try
{
    Programmer parmed4 = new("Neptune", 0, "C#");
    parmed4.Talk();
}
catch (ProgrammerException er)
{
    Console.WriteLine(er.Message);
}
catch (WorkerException er)
{
    Console.WriteLine(er.Message);
}
catch (PersonException er)
{
    Console.WriteLine(er.Message);
}
finally
{
    Console.WriteLine("Finally... It's done");
}
try
{
    try
    {
        Programmer parmed4 = new();
        parmed4.Talk();
    }
    catch
    {
        Console.WriteLine("Got error");
        throw;
    }
}
catch (PersonException er)
{
    Console.WriteLine(er.Message);
}
finally
{
    Console.WriteLine("Finally... It's done");
}

int i = 3;
Debug.Assert(i > 3, "BUG! I HATE BUGS!");
