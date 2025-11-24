using System.Runtime.Serialization;
using System.Xml.Serialization;
interface ITalk
{
    void Talk();
}
[Serializable]
abstract public class SleepTalk
{
    public abstract void Talk();
}
[Serializable]

public class Person : SleepTalk, ITalk
{
    public string name;
    public Person(string n = "Nameless") { name = n; }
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
[Serializable]
[XmlRoot]
public class Warman : Person
{
    public int age;
    public Warman(int a) : base()
    {
        age = a;
    }
    public Warman(string a, int s)
    {
        age = s;
        name = a;
    }
    public Warman() : base()
    {
        age = 20;
    }
    public override void Talk()
    {
        Console.WriteLine($"Hi, my name is {name} and I'm {age} years old");
    }
}