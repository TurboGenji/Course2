using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

Collection workers = new Collection();

workers.Add(new Worker(1, "Alex"));
workers.Add(new Worker(2, "Alice"));
Console.WriteLine("All Workers:\n");
foreach(Worker worker in workers)
{
    Console.WriteLine(worker.ToString());
}

Console.WriteLine("Get worker with ID = 1\n");
var find = workers.Get(1);
Console.WriteLine(find.ToString());
Console.WriteLine("Remove worker by ID = 1\n");
workers.Remove(1);



//2 задание

List<int> s = new List<int> { 1, 2, 3,4,5,6,7 };

foreach(int i in s)
{
    Console.Write(i.ToString() + ' ');
}
Console.WriteLine();
s.RemoveRange(0, s.Count / 2);
foreach (int i in s)
{
    Console.Write(i.ToString() + ' ');
}
Console.WriteLine();
s.Add(12);
s.Insert(0, 10);

s.AddRange(new[] { 10, 12, 2 });
foreach (int i in s)
{
    Console.Write(i.ToString() + ' ');
}
Console.WriteLine() ;
Dictionary<int, int> ss = new Dictionary<int, int>();
int key = 1;
foreach(int i in s)
{
    ss.Add(key++, i);
}
foreach(var i in ss)
{
    Console.WriteLine($"Key: {i.Key}, Value: {i.Value}");
}

foreach(var i in ss)
{
    if (i.Value == 2)
    {
        Console.WriteLine($"Found by key {i.Key}");
        break;
    }
}


//3 задание

ObservableCollection<Worker> sss = new ObservableCollection<Worker>();

sss.CollectionChanged += InCheck;
sss.Add(new Worker(1, "Alex"));

static void InCheck(object sender, NotifyCollectionChangedEventArgs e)
{
    switch(e.Action) {
        case NotifyCollectionChangedAction.Add:
                Console.WriteLine("Added");
            break;
        case NotifyCollectionChangedAction.Remove:
            Console.WriteLine("Removed");
            break;
        case NotifyCollectionChangedAction.Replace:
            Console.WriteLine("Replaced");
            break;
        case NotifyCollectionChangedAction.Reset: Console.WriteLine("Reseted");
            break;
    }
}

class Worker
{
    public int ID {get; set;}
    public string Name { get; set;}
    public Worker(int ID, string name)
    {
        this.ID = ID;
        this.Name = name;
    }
    public void Work()
    {
        Console.WriteLine("Works");
    }
    public override string ToString()
    {
        return $"ID: {ID}, Name: {Name}";
    }

}

class Collection : IEnumerable<Worker>
{
    Hashtable workers = new Hashtable();
    public void Add(Worker worker)
    {
        if (!workers.ContainsKey(worker.ID))
        {
            workers.Add(worker.ID, worker);
        }
        else
        {
            Console.WriteLine($"Worker with ID {worker.ID} already exists.");
        }
    }
    public void Remove(int id)
    {
        if (workers.ContainsKey(id))
        {
            workers.Remove(id);
        }
        else
        {
            Console.WriteLine($"Worker with ID {id} not found.");
        }
    }
    public Worker Get(int id)
    {
        if (workers.ContainsKey(id))
        {
            return (Worker)workers[id];
        }
        else
        {
            Console.WriteLine($"Worker with ID {id} not found.");
            return null;
        }
    }
    public IEnumerator<Worker> GetEnumerator()
    {
        foreach (DictionaryEntry entry in workers)
        {
            yield return (Worker)entry.Value;
        }
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}