using System.Linq;

Console.WriteLine("Задание 1");
string[] Month = { "Janyary", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Запрос выбирающий последовательность месяцев с длиной строки равной n");
Console.ResetColor();
Console.WriteLine("Введите число n");
int n1 = Convert.ToInt32(Console.ReadLine());
IEnumerable<string> result1 = from n in Month
                              where n.Length == n1
                              select n;

Console.WriteLine($"Вывод месяцев, длина которых равна {n1} символа: ");
foreach (string name in result1)
    Console.WriteLine("{0}", name);
Console.WriteLine("----------------------------------------\n");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Запрос, возвращающий только летние и зимние месяцы");
Console.ResetColor();
IEnumerable<string> result2 = Month
     .Where(n => n == "June" || n == "July" || n == "August" || n == "December" || n == "January" || n == "February")
    .Select(n => n);

foreach (string name in result2)
    Console.WriteLine("{0}", name);
Console.WriteLine("----------------------------------------\n");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Запрос, вывода месяцев в алфавитном порядке");
Console.ResetColor();
IEnumerable<string> result3 = Month
    .OrderBy(n => n)
    .Select(n => n);

foreach (string name in result3)
    Console.WriteLine("{0}", name);
Console.WriteLine("----------------------------------------\n");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Запрос, считающий количество месяцев, содержащих букву «u» и длинной строки не менее 4 символов");
Console.ResetColor();
int result4 = Month
    .Where(n => n.Contains("u") && n.Length >= 4)
    .Count();

Console.WriteLine($"Количество месяцев, содержащих букву «u» и длинной строки не менее 4 символов: {result4}");
Console.WriteLine("----------------------------------------\n");

List<VECTOR> s = new List<VECTOR>();
s.Add(new VECTOR([1, 2]));
s.Add(new VECTOR([1, 3]));
s.Add(new VECTOR([1, 4]));
s.Add(new VECTOR([1, 5]));
s.Add(new VECTOR([2, 1]));
s.Add(new VECTOR([3, 3]));
s.Add(new VECTOR([4, 3]));
s.Add(new VECTOR([5, 3]));
s.Add(new VECTOR([3, 1]));
s.Add(new VECTOR([1, 3]));

var has0 = s.Where(n => n.Vector[0] == 0 || n.Vector[1] == 0).Count();

int least = s[0].GetModule();
foreach(VECTOR v in s)
{
    if (v.GetModule() < least) least = v.GetModule();
}
var leastarr = s.Where(n => n.GetModule() == least).ToArray();

int max = s[0].GetModule();
foreach (VECTOR v in s)
{
    if (v.GetModule() > least) least = v.GetModule();
}
var maxarr = s.Where(n => n.GetModule() == least).ToArray();

var arr = s.Where(n => n.Vector.Length == 3 || n.Vector.Length == 5 || n.Vector.Length == 7).ToArray();

var ordered = s.OrderBy(n => n.Vector.Length).ToArray();

var BigCustom = from i in s
                where  i.Vector.Length == 2
                where i.Vector[0] == 1
                orderby i.Vector[1], i.GetModule()
                select i;

var joined = from i in maxarr
             join d in leastarr
             on i.Vector.Length equals d.Vector.Length
             select i;