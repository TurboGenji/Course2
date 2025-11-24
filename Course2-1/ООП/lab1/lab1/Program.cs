using System;
using System.Runtime.InteropServices;
using System.Text;
using static System.Console;

static (int max, int min, int sum, char letter) main(int[] arr, string str)
{
    (int max, int min, int sum, char letter) returnable;
    returnable.letter = str[0];
    returnable.max = arr.Max();
    returnable.min = arr.Min();
    returnable.sum = arr.Sum();
    return returnable;
}

task1_1();
task1_2();
task1_3();
task1_4();
task1_5();
task2();
task3();
task4();
main([2, 3, 4, 6, 7], "Give me your money");
unchecking();
checking();

static void task1_1()
{
    Boolean yesNo = true;
    WriteLine(yesNo);
    byte t1 = 1;
    WriteLine(t1);
    sbyte t2 = -1;
    WriteLine(t2);
    char t3 = 's';
    WriteLine(t3);
    decimal t4 = 0.1m;
    WriteLine(t4);
    double t5 = 0.1;
    WriteLine(t5);
    float t6 = 0.2f;
    WriteLine(t6);
    int t7 = 5;
    WriteLine(t7);
    uint t8 = 6;
    WriteLine(t8);
    nint t9 = 7;
    WriteLine(t9);
    nuint t10 = 8;
    WriteLine(t10);
    long t11 = 9;
    WriteLine(t11);
    ulong t12 = 10;
    WriteLine(t12);
    short t13 = 2;
    WriteLine(t13);
    ushort t14 = 3;
    WriteLine(t14);
    WriteLine();
}

static void task1_2()
{
    WriteLine("Неявное приведение");
    short neya1 = 1;
    long neyaInto = neya1;
    WriteLine(neyaInto);

    char neya2 = 'a';
    neyaInto = neya2;
    WriteLine(neyaInto);

    int neya3 = 3;
    neyaInto = neya3;
    WriteLine(neyaInto);

    uint neya4 = 2;
    neyaInto = neya4;
    WriteLine(neyaInto);

    ushort neya5 = 10;
    neyaInto = neya5; 
    WriteLine(neyaInto);

    WriteLine("Явное приведение");

    long yawInto;
    float yaw1 = 2.0f;
    yawInto = (long)yaw1;
    WriteLine(yawInto);

    int yaw2 = 12;
    yawInto = (long)yaw2;
    WriteLine(yawInto);

    double yaw3 = 2.3;
    yawInto = (long)yaw3;
    WriteLine(yawInto);

    uint yaw4 = 203;
    yawInto = (long)yaw4; 
    WriteLine(yawInto);

    char yaw5 = 'f';
    yawInto = (long)yaw5;
    WriteLine(yawInto);
    WriteLine();
}

static void task1_3()
{
    int outside = 9;
    //упаковка
    object get = outside;
    //распаковка
    int getOut = (int)get;
    WriteLine(getOut);
    WriteLine();
}

static void task1_4()
{
    var i = 9;
    int get = i;
    WriteLine(get);
    WriteLine();
}

static void task1_5()
{
    int? nulable = null;
    WriteLine(nulable);
}


static void task2()
{

    
    part1();
    part2();
    part3();
    part4();
    static void part1()
    {
        string first = "Hello";
        string second = "Hi";
        string third = "Hi";
        if (first == second)
        {
            WriteLine(first);
        }
        else WriteLine(second);

        if (second == third) { WriteLine("Same"); }
        else WriteLine("Not same");
    }
    static void part2() {
        string first = "Всем привет. ";
        string second = "Как ваши дела? ";
        string third = "Не желаете чаю? ";
        WriteLine(String.Concat(first, second, third));
        var copyto = first.ToCharArray();
        WriteLine(copyto);
        WriteLine(third.Substring(11));
        string[] words = third.Split(' ');
        foreach(string word in words) {
            WriteLine(word);
        }
        string lol = first.Insert(first.IndexOf('.') + 2, third);
        WriteLine(lol);

        WriteLine(first.Remove(4));
        WriteLine(first.Remove(0, 5));

        //интерполяция
        string tea = third.Remove(0,third.IndexOf('?') - 3);
        WriteLine($"Не желаете {tea}");
    }
    static void part3()
    {
        string first = null;
        string second = "lol";
        string third = "";
        WriteLine(string.IsNullOrEmpty(first));
        WriteLine(string.IsNullOrEmpty(second));
        WriteLine(string.IsNullOrEmpty(third));
    }
    static void part4()
    {
        StringBuilder task = new StringBuilder("Fine ");

        task.Remove(4, 1);

        task.Insert(0, "Argh... ");
        task.Append(". I'll do it");
        WriteLine(task.ToString());
    }
}

static void task3()
{
    WriteLine("\nTask 3");
    part1();
    part2();
    part3();
    part4();
    static void part1()
    {
        int[][] arr = new int[3][];
        arr[0] = [3,4,5];
        arr[1] = [4,5,6];
        arr[2] = [6,7,8];
        
        for (int i = 0;i < arr.Length; i++)
        {
            for (int d = 0;d < 3; d++)
            {
                Write($"{arr[i][d]} ");
            }
            WriteLine();
        }
    }
    static void part2()
    {
        string[] arr = new string[3];
        arr[0] = "I've lost CTRL";
        arr[1] = "There is no ESC";
        arr[2] = "Just give me some Space";
        foreach(string s in arr)
        {
            WriteLine(s);
        }
        WriteLine($"Длина этого массива: {arr.Length}");
        WriteLine("Введите какой элемент хотите изменить? (макс 3)");
        int i;
        do
        {
            i = Convert.ToInt32(ReadLine());
            if (i <= 0 || i > 3) WriteLine("Введен несуществующий элемент");
        } while (i <= 0 && i > 3);
        i--;
        WriteLine("С какого элемента вы хотите изменить?");
        int k;
        do
        {
            k = Convert.ToInt32(ReadLine());
            if (k < 1 || k > arr[i].Length) WriteLine("Введен несуществующий элемент");
        } while (k < 1 || k > arr[i].Length);
        k--;
        WriteLine("Введите строку для изменения:");
        string change = ReadLine();
        var result = arr[i].Insert(k, change);
        WriteLine(result);
    }
    static void part3()
    {
        int[][] arr = new int[3][];
        arr[0] = [2, 3];
        arr[1] = [3, 4, 5];
        arr[2] = [4, 5, 6, 7];
        for(int i = 0; i < arr.Length; i++)
        {
            for (int d = 0; d< arr[i].Length;d++)
            {
                Write($"{arr[i][d]} ");
            }
            WriteLine();
        }
    }
    static void part4()
    {
        var arr = new int[3][];
        var str = new String("lol");
    }
}

static void task4()
{
    (int, string, char, string, ulong) nice = (5, "Lol", 's', "Please", 30);
    (int, string, char, string, ulong) bad = (5, "Lol", 's', "Please", 30);
    part1(nice);
    part2(nice, bad);
    static void part1((int, string, char, string, ulong) gay)
    {
        WriteLine($"{gay.Item1}, {gay.Item2}, {gay.Item3}, {gay.Item4}, {gay.Item5}");
        WriteLine("Введите номера элементов, которые хотите вывести");
        do
        {
            var i = ReadLine();
            var splitted = i.Split();
            var items = new int[splitted.Length];
            for (int d = 0; d < splitted.Length; d++)
            {
                items[d] = Convert.ToInt32(splitted[d]);
                if (items[d] > 5 || items[d] < 1)
                { WriteLine($"Отсутствует элемент под номером {items[d]}"); continue; }
            }
            foreach (var item in items)
            {
                switch (item)
                {
                    case 1: WriteLine(gay.Item1); break;
                    case 2: WriteLine(gay.Item2); break;
                    case 3: WriteLine(gay.Item3); break;
                    case 4: WriteLine(gay.Item4); break;
                    case 5: WriteLine(gay.Item5); break;
                }
            }
            break;
        } while (true);

    }
    static void part2((int, string, char, string, ulong) one, (int, string, char, string, ulong) two)
    {
        if (one == two) WriteLine("Really?");
        else WriteLine("Fine");
    }
}

static void checking()
{
    int i = int.MaxValue;

    checked
    {
        WriteLine(i + 2);
    }
}
static void unchecking()
{
    int i = int.MaxValue;
    unchecked
    {
        WriteLine(i + 2);
    }
}