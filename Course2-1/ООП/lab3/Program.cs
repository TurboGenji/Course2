using System.Reflection.Metadata.Ecma335;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

Stack s1 = new Stack([1,3,4,6]);
Stack s2 = new Stack([-1,4,5,7]);
var t = "I'm done! I can't!!";

Console.WriteLine("How many screams: " + t.HowManyScream());
Console.WriteLine("Is there negative in s1? " + s1.CheckIfThereAreNegative());
Console.WriteLine("Is there negative in s2? " + s2.CheckIfThereAreNegative());
Console.WriteLine("s1 << s2: " + (s1 << s2).ToString());
Console.WriteLine("s1 - 3: " + (s1 - 3).ToString());
Console.WriteLine("s1++: " + (s1++).ToString());
Console.WriteLine(s1.production.organisation);
Console.WriteLine(s1.developer.name);

int[] temp = StatisticOperation.Sum(s1, s2);
Console.Write("StatisticOperation.Sum(s1,s2): ");
foreach(int i in temp) Console.Write(i.ToString() + ' ');
Console.WriteLine("\n");
Console.WriteLine("StatisticOperation.DiffOfMaxMin(s1): " + StatisticOperation.DiffOfMaxMin(s1) + '\n');
Console.WriteLine("StatisticOperation.HeightOfStack(s1): " + StatisticOperation.HeightOfStack(s1));
sealed class Stack
{
    protected int[] _stack;
    private string _str = "";
    public Production production;
    public Developer developer;
    public int[] stack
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
    public Stack()
    {
        _stack = new int[1];
        _stack[0] = 0;
        production = new();
        developer = new();
    }
    public Stack(int[] stack)
    {
        _stack = stack;
        production = new();
        developer = new();
    }
    public Stack(int[] stack, string s)
    {
        _stack = stack;
        _str = s;
        production = new();
        developer = new();
    }
    private void Push(int i)
    {
        if (_stack.Length == 1 && _stack[0] == 0)
        {
            _stack[0] = i;
            return;
        }
        int[] temp = new int[this._stack.Length];
        for (int d = 0; d <  temp.Length; d++) temp[d] = this._stack[d];
        _stack = new int[_stack.Length + 1];
        for (int d = 0; d < temp.Length; d++) this._stack[d] = temp[d];
        _stack[_stack.Length - 1] = i;
    }
    public static Stack operator -(Stack stack, int what)
    {
        Stack temp = new();
        for (int i = 0; i < stack._stack.Length; i++) temp.Push(stack._stack[i]);
        for (int i = 0; i < temp._stack.Length; i++)
        {
            var tem = new int[temp._stack.Length - 1];
            if (temp._stack[i] == what)
            {
                if (i != (temp._stack.Length - 1))
                    for (int d = i; d < temp._stack.Length - 1; d++)
                        temp._stack[d] = stack._stack[d + 1];
                for (int d = 0; d < tem.Length; d++)
                    tem[d] = temp._stack[d];
                temp._stack = tem;
            }

        }
        return temp;
    }
    public static Stack operator ++(Stack stack)
    {
        stack.Push(stack._stack[stack._stack.Length - 1]);
        return stack;
    }
    public static Stack operator <<(Stack stack1, Stack stack2) {
        Stack temp = new(stack1._stack);
        for (int i = 0; i < stack2._stack.Length; i++)
        {
            bool check = false;
            for (int d = 0; d < stack1._stack.Length && !check; d++)
            {
                check = stack1._stack[d] == stack2._stack[i];
            }
            if (!check)
            {
                temp.Push(stack2._stack[i]);
            }
        }
        return temp;
    }
    public int HowManyScreams() {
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
        foreach (int i in this._stack) { temp += i.ToString() + " "; }
        return temp;
    }
}

static class StatisticOperation
{
    public static int[] Sum(Stack stack1, Stack stack2)
    {
        int min = stack1.stack.Length < stack2.stack.Length ? stack1.stack.Length : stack2.stack.Length;
        int max = stack1.stack.Length < stack2.stack.Length ? stack2.stack.Length : stack1.stack.Length;
        int[] temp = new int[max];
        for (int i = 0; i < max; i++)
            if (i < min) temp[i] = stack1.stack[i] + stack2.stack[i];
            else temp[i] = max == stack1.stack.Length ? stack1.stack[i] : stack2.stack[i];
        return temp;
    }
    public static int DiffOfMaxMin(Stack stack1) {
        var temp = stack1.stack;
        int max = temp[0];
        int min = temp[0];
        foreach (int i in temp)
        {
            if (i < min) min = i;
            if (i > max) max = i;
        }
        return max - min;
    }
    public static int HeightOfStack(Stack stack)
    {
        return stack.stack.Length;
    }
    public static int HowManyScream(this string str)
    {
        var temp = str.Split('!');
        int i = temp.Length;
        foreach (string s in temp)
        {
            if (s == "") i--;
        }
        return i;
    }
    public static bool CheckIfThereAreNegative(this Stack stack)
    {
        var temp = stack.stack;
        bool check = false;
        foreach (int i in temp)
        {
            if (check = i < 0)
            {
                break;
            }
        }
        return check;
    }
}