using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;


internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            CollectionType<int> CollectionType1 = new([1, 2, 3]);
            CollectionType1.Add(1);

            CollectionType<float> CollectionType2 = new([1, 2, 3]);
            CollectionType2.Add((float)2.0);

            CollectionType<Person> CollectionType3 = new();
            CollectionType3.Add(new Person());
            CollectionType1.WriteIn();
            CollectionType1.ReadOut();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            Console.WriteLine("Program is complete");
        }
    }
}

interface ILab <T>
{
    void Add(T value);
    void Delete(int value);
    void Show(int value);
}

sealed class CollectionType <T> : ILab<T>
{
    StreamReader RStream;
    StreamWriter WStream;
    protected T[] _stack;
    protected string[] readin;
    private string _str = "";
    public Production production;
    public Developer developer;
    public T[] stack
    {
        set { }
        get { return _stack; }
    }
    public class Production
    {
        readonly int Id;
        public readonly string organisation;
        public Production()
        {
            organisation = "BELSTU";
        }
    }
    public class Developer
    {
        public string name;
        public int id;
        public string place;
        public Developer(string i = "Alex", int d = 12, string s = "PI")
        {
            name = i;
            id = d;
            place = s;
        }
    }
    public CollectionType()
    {
        _stack = new T[1];
        production = new();
        developer = new();
    }
    public CollectionType(T[] stack)
    {
        _stack = stack;
        production = new();
        developer = new();
    }
    public CollectionType(T[] stack, string s)
    {
        _stack = stack;
        _str = s;
        production = new();
        developer = new();
    }
    private void Push(T i)
    {
        if (_stack.Length == 1)
        {
            _stack[0] = i;
            return;
        }
        T[] temp = new T[this._stack.Length];
        for (int d = 0; d < temp.Length; d++) temp[d] = this._stack[d];
        _stack = new T[_stack.Length + 1];
        for (int d = 0; d < temp.Length; d++) this._stack[d] = temp[d];
        _stack[_stack.Length - 1] = i;
    }
    public static CollectionType<T> operator ++(CollectionType<T> stack)
    {
        stack.Push(stack._stack[stack._stack.Length - 1]);
        return stack;
    }
    public int HowManyScreams()
    {
        var temp = this._str.Split('!');
        int i = temp.Length;
        foreach (string s in temp)
        {
            if (s == "") i--;
        }
        return i;
    }
    public override string ToString()
    {
        string temp = "";
        foreach (T i in this._stack) { temp += i.ToString() + " "; }
        return temp;
    }

    public void Add(T value)
    {
        if (_stack.Length == 1)
        {
            _stack[0] = value;
            return;
        }
        T[] temp = new T[this._stack.Length];
        for (int d = 0; d < temp.Length; d++) temp[d] = this._stack[d];
        _stack = new T[_stack.Length + 1];
        for (int d = 0; d < temp.Length; d++) this._stack[d] = temp[d];
        _stack[_stack.Length - 1] = value;
        return;
    }
    public void Delete(int value)
    {
        if (value < 0 || value >= this._stack.Length) throw new Exception("Out of range");
        for (int i = value; i < this._stack.Length - 1; i++)
            this._stack[i] = this._stack[i + 1];
        return;
    }
    public void Show(int value)
    {
        if (value < 0 || value >= this._stack.Length) throw new Exception("Out of range");
        Console.WriteLine(this._stack[value].ToString());
        return;
    }

    public void WriteIn()
    {
        WStream = new("C:\\BELSTU\\Course2-1\\ООП\\lab7\\text1.txt");
        Type t = typeof(T);
        this.WStream.Write(t.ToString() + "\n");
        foreach (T t2 in this._stack) this.WStream.Write(t2.ToString() + " ");
        this.WStream.Write("\n");
        WStream.Close();
    }
    public void ReadOut()
    {
        RStream = new("C:\\BELSTU\\Course2-1\\ООП\\lab7\\text2.txt");
        readin = new string[1];
        var temp = new string[1];
        string str = RStream.ReadLine();
        if (str == null) throw new Exception("Nothing to read");
        while (str != null)
        {
            readin[readin.Length - 1] = str;
            temp = readin;
            readin = new string[readin.Length + 1];
            for (int i = 0; i < temp.Length; i++)
                readin[i] = temp[i];
            str = RStream.ReadLine();
        }
        RStream.Close();
    }
}


interface ITalk
{
    void Talk();
}

abstract class SleepTalk
{
    public abstract void Talk();
}

class Person: SleepTalk, ITalk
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