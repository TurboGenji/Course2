Director director = new Director();

Tokar tokar1 = new Tokar("Loh", 10);
Tokar tokar2 = new Tokar("Max", 10);

Student student1 = new Student("Alex", 100);
Student student2 = new Student("Klein", 1);

director.RaiseSalary += tokar1.OnRaiseSal;
director.RaiseSalary += student2.OnRaiseSal;

director.Penalty += tokar2.OnPenalty;
director.Penalty += student1.OnPenalty;

director.RaiseEmploerSalary(1000);
director.PenaltyEmployer(10);

Finale s = director.RaiseEmploerSalary;
s(1); 
void AddS(string s)
{
    s += 'S' + s;
}

void DeleteS(string s)
{
    if (s[0] == 'S')
    {
        s = s.Substring(1);
    }
}

void Insert(string s)
{
    s = s.Insert(1, "Hi");
}
director.hi += AddS;
director.hi += DeleteS;
director.hi += Insert;
director.hi += DeleteS;
director.hi += AddS;

director.Hi("name");
class Director
{
    public event Action<string> hi;
    public event Action<int> RaiseSalary;
    public event Action<int> Penalty;

    public Director()
    {
        RaiseSalary += (int i) => { Console.WriteLine("Raising salary"); };
        Penalty += (int i) => { Console.WriteLine("Penalty incoming"); };
    }

    public void RaiseEmploerSalary(int salary)
    {
        RaiseSalary?.Invoke(salary);
    }
    public void Hi(string s)
    {
        hi?.Invoke(s);
    }

    public void PenaltyEmployer(int penalty)
    {
        Penalty?.Invoke(penalty);
    }
}

class Tokar
{
    public string Name { get; set; }
    public int Salary { get; set; }
    public Tokar(string name, int salary)
    {
        Name = name;
        Salary = salary;
    }

    public void OnRaiseSal(int salary)
    {
        Salary =+ salary;
    }

    public void OnPenalty( int s) 
    {
        Salary = -s;
    }
}

class Student
{
    public string Name { get; set; }
    public int Salary { get; set;}
    public Student (string s, int i)
    {
        Name = s;
        Salary = i;
    }
    public void OnRaiseSal(int s)
    {
        Salary += s;
    }
    public void OnPenalty(int s)
    {
        Salary -= s;
    }
}

delegate void Finale(int salary);
