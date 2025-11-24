using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
class PersonException : Exception
{
    public PersonException(string message) : base(message) { }
}
class WorkerException : PersonException
{
    public WorkerException(string message) : base(message) { }
}
class ProgrammerException : WorkerException
{
    public ProgrammerException(string message) : base(message) { }
}
interface ITalk
{
    void Talk();
}

abstract class SleepTalk
{
    public abstract void Talk();
}

class Person : SleepTalk, ITalk
{
    public string name;
    public int age;
    public Person(string n = "Nameless")
    {
        if (n == "Nameless") throw new PersonException("PERSON ERROR: Cannot be defined without a name");
        name = n; age = 18;
    }

    void ITalk.Talk() => Console.WriteLine("Interface method");
    public override void Talk()
    {
        Console.WriteLine("Abstract method");
    }

    public override string ToString()
    {
        return name;
    }
}

sealed class Warman : Person
{
    public new int age;
    public Warman(int a) : base()
    {
        age = a;
    }
    public Warman(string a, int s) : base(a)
    {
        age = s;
    }
    public override void Talk()
    {
        Console.WriteLine($"Hi, my name is {name} and I'm {age} years old");
    }
}

abstract class Studing : Person
{
    public int year;
    public Studing (string n = "Nameless", int i = 1) : base(n)
    {
        year = i;
    }
    override public void Talk()
    {
        Console.WriteLine($"Hi, I'm {name} and I'm studing for {year} years");
    }
    public override string ToString()
    {
        return base.ToString() + $" {year}";
    }
}


sealed class Student : Studing
{
    public Student(string n, int y) : base(n, y)
    {
    }
    public Student() : base()
    {
        return;
    }
    public override void Talk()
    {
        base.Talk();
        Console.WriteLine("By the way, I'm going to the university\n");
    }
    public override string ToString()
    {
        return base.ToString();
    }
}

sealed class StudentOut : Studing
{
    public StudentOut(string n, int y) : base(n, y)
    {
    }
    public StudentOut() : base()
    {
        return;
    }
    public override void Talk()
    {
        base.Talk();
        Console.WriteLine("By the way, I'm studing from home\n");
    }
    public override string ToString()
    {
        return base.ToString();
    }
}

abstract class Working : Person
{
    public int cash;
    public Working() : base() { cash = 0; }
    public Working(string n, int d = 0) : base(n)
    {
        if (d <= 0) throw new WorkerException("WORKER ERROR: That's too sad. Try giving him more");
        cash = d;
    }
    public Working(int cash)
    {
        this.cash = cash;
    }

    public override void Talk()
    {
        Console.WriteLine($"Today... I, {name}, have only {cash}");
    }
    public override string ToString()
    {
        return base.ToString() + $" {cash}";
    }
}

sealed class Tokar : Working
{
    public string wish;
    public Tokar() : base() { wish = "nothing"; }
    public Tokar(string name, string wish, int money) : base(name, money)
    {
        this.wish = wish;
    }
    public new void Talk()
    {
        base.Talk();
        Console.WriteLine($"Now I only wish for {wish}\n");
    }
    public override string ToString()
    {
        return base.ToString() + $" {wish}";
    }
}

sealed partial class Programmer : Working
{
    public string progLang;
    public Programmer() : base() { progLang = "HTML"; }

    public new void Talk()
    {
        base.Talk();
        Console.WriteLine($"By the way, I'm programming in {progLang}\n");
    }
    public override string ToString()
    {
        return base.ToString() + $" {progLang}";
    }
}

static class Printer
{
    static public void IAmPrinting(Person someobj)
    {
        Console.WriteLine($"Printing: {someobj.ToString()}");
    }
}


enum Langs
{
    HTML = 0,
    C
};
struct Rover
{
    string name;
    public Rover()
    {
        name = "Nickname";
    }
}

class FocusGroup
{
    Person[] people = new Person[1];
    public Person person
    {
        get { return people[0]; }
        set { }
    }
    public Person[] container
    {
        get { return people; }
    }
    public void Add(Person i)
    {
        people[people.Length - 1] = i;
        Person[] temp = people;
        people = new Person[people.Length + 1];
        for (int d = 0; d < temp.Length; d++)
        {
            people[d] = temp[d];
        }
    }
    public int StudentCount()
    {
        int d = 0;
        foreach (Person i in people)
        {
            if (i is Student) d++;
        }
        return d;
    }
    public void SortByAge()
    {
        for (int i = 0; i < people.Length; i++)
        {
            for (int j = i; j < people.Length; j++)
            {
                if (people[i].age > people[j].age)
                {
                    Person temp = people[i];
                    people[i] = people[j];
                    people[j] = temp;
                }
            }
        }
    }
    public Programmer[] INeedToFixPrinter()
    {
        Programmer[] temp = new Programmer[1];
        foreach (Person i in people) if (i is Programmer)
            {
                temp[temp.Length - 1] = (Programmer)i;
                Programmer[] Temp = temp;
                temp = new Programmer[temp.Length + 1];
                for (int d = 0; d < temp.Length; d++)
                {
                    temp[d] = Temp[d];
                }
            }
        return temp;
    }
}

