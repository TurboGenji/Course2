using System;
using DAL_Celebrity;
using Microsoft.EntityFrameworkCore;
namespace DAL_Celebrity_MSSQL
{
    public interface IRepository : DAL_Celebrity.IRepository<Celebrity, LifeEvent>, IDisposable { }
    public class Celebrity
    {
        public Celebrity() { this.FullName = string.Empty; this.Nationality = string.Empty; }
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Nationality { get; set; }
        public string? ReqPhotoPath { get; set; }
        public virtual bool Update(Celebrity c)
        {
            this.Id = c.Id;
            this.FullName = c.FullName;
            this.Nationality = c.Nationality;
            this.ReqPhotoPath = c.ReqPhotoPath;
            return true;
        }
    }
    public class LifeEvent
    {
        public LifeEvent()
        {
            this.Description = string.Empty;
        }
        public int Id { get; set; }
        public int CelebrityId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string? ReqPhotoPath { get; set; }
        public virtual bool Update(LifeEvent LifeEvent)
        {
            this.Id = LifeEvent.Id;
            this.CelebrityId = LifeEvent.CelebrityId;
            this.Date = LifeEvent.Date;
            this.Description = LifeEvent.Description;
            this.ReqPhotoPath = LifeEvent.ReqPhotoPath;
            return true;
        }
    }
    public class Repository : IRepository
    {
        Context context;
        public Repository() { this.context = new Context(); }
        public Repository(string connectionString)
        {
            this.context = new Context(connectionString);
        }
        public static IRepository Create() { return new Repository(); }
        public static IRepository Create(string connectionString) { return new Repository(connectionString); }
        public List<Celebrity> GetAllCelebrities() { return this.context.Celebrities.ToList<Celebrity>(); }
        public Celebrity? GetCelebrityById(int Id)
        {
            List<Celebrity> celebrities = this.GetAllCelebrities();
            foreach (Celebrity celebrity in celebrities)
            {
                if (celebrity.Id == Id) return celebrity;
            }
            return null;
        }
        public bool AddCelebrity(Celebrity celebrity)
        {
            List<Celebrity> celebrities = GetAllCelebrities();
            foreach (Celebrity c in celebrities)
            {
                if (celebrity.Id == c.Id) return false;
            }
            this.context.Celebrities.Add(celebrity);
            this.context.SaveChanges();
            return true;
        }
        public bool DelCelebrity(int Id)
        {
            List<Celebrity> celebrities = GetAllCelebrities();
            foreach (Celebrity celebrity in celebrities)
            {
                if (celebrity.Id == Id)
                {
                    this.context.Celebrities.Remove(celebrity);
                    this.context.SaveChanges();
                    return true;
                }
            }
            return false;
        }
        public bool UpdCelebrity(int Id, Celebrity celebrity)
        {
            List<Celebrity> celebrities = GetAllCelebrities();
            foreach (Celebrity c in celebrities)
            {
                if (c.Id == Id)
                {
                    DelCelebrity(c.Id);
                    celebrity.Id = 0;
                    AddCelebrity(celebrity);
                    return true;
                }
            }
            return false;
        }
        public List<LifeEvent> GetAllLifeEvents()
        {
            return this.context.LifeEvents.ToList<LifeEvent>();
        }
        public LifeEvent? GetLifeEventById(int Id)
        {
            List<LifeEvent> LifeEvents = GetAllLifeEvents();
            foreach (LifeEvent l in LifeEvents)
            {
                if (l.Id == Id)
                    return l;
            }
            return null;
        }
        public bool AddLifeEvent(LifeEvent LifeEvent)
        {
            List<LifeEvent> LifeEvents = GetAllLifeEvents();
            foreach (LifeEvent l in LifeEvents)
            {
                if (LifeEvent.Id == l.Id)
                    return false;
            }
            this.context.LifeEvents.Add(LifeEvent);
            this.context.SaveChanges();
            return true;
        }
        public bool DelLifeEvent(int Id)
        {
            List<LifeEvent> LifeEvents = GetAllLifeEvents();
            foreach (LifeEvent l in LifeEvents)
            {
                if (l.Id == Id)
                {
                    this.context.LifeEvents.Remove(l);
                    this.context.SaveChanges();
                    return true;
                }
            }
            return false;
        }
        public bool UpdLifeEvent(int Id, LifeEvent LifeEvent)
        {
            List<LifeEvent> LifeEvents = GetAllLifeEvents();
            foreach (LifeEvent l in LifeEvents)
            {
                if (l.Id == LifeEvent.Id && Id != l.Id)
                {
                    return false;
                }
                if (Id == l.Id)
                {
                    DelLifeEvent(Id);
                    AddLifeEvent(LifeEvent);
                }
            }
            return false;
        }
        public List<LifeEvent> GetLifeEventsByCelebrityId(int celebrityId)
        {
            List<LifeEvent> LifeEvents = GetAllLifeEvents();
            List<LifeEvent> temp = new List<LifeEvent>();
            foreach (LifeEvent l in LifeEvents)
            {
                if (l.CelebrityId == celebrityId) temp.Add(l);
            }
            return temp;
        }
        public Celebrity? GetCelebrityByLifeEventId(int LifeEventId)
        {
            List<Celebrity> celebrities = GetAllCelebrities();
            List<LifeEvent> LifeEvents = GetAllLifeEvents();
            foreach (LifeEvent l in LifeEvents)
            {
                if (l.Id == LifeEventId)
                {
                    foreach (Celebrity celebrity in celebrities)
                    {
                        if (celebrity.Id == l.CelebrityId)
                        {
                            return celebrity;
                        }
                    }
                }
            }
            return null;
        }
        public int? GetCelebrityIdByName(string name)
        {
            List<Celebrity> celebrities = GetAllCelebrities();
            foreach (Celebrity celebrity in celebrities)
            {
                if (celebrity.FullName.Contains(name)) return celebrity.Id;
            }
            return null;
        }
        public void Dispose()  { }
    }
    public class Context : DbContext
    {
        public string? ConnectionString { get; private set; } = null;
        public Context(string connectionString) : base()
        {
            ConnectionString = connectionString;
        }
        public Context() : base() { }
        public DbSet<Celebrity> Celebrities { get; set; }
        public DbSet<LifeEvent> LifeEvents { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            

            if (ConnectionString is null) ConnectionString = @"Data source=LALL\SQLEXPRESS;Trusted_Connection=true;Initial Catalog=LES01;TrustServerCertificate=true;";
            optionsBuilder.UseSqlServer(this.ConnectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Celebrity>().ToTable("Celebrities").HasKey(p => p.Id);
            modelBuilder.Entity<Celebrity>().Property(p => p.Id).IsRequired();
            modelBuilder.Entity<Celebrity>().Property(p => p.FullName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Celebrity>().Property(p => p.Nationality).IsRequired().HasMaxLength(2);
            modelBuilder.Entity<Celebrity>().Property(p => p.ReqPhotoPath).HasMaxLength(200);

            modelBuilder.Entity<LifeEvent>().ToTable("LifeEvents").HasKey(p => p.Id);
            modelBuilder.Entity<LifeEvent>().ToTable("LifeEvents");
            modelBuilder.Entity<LifeEvent>().Property(p => p.Id).IsRequired();
            modelBuilder.Entity<LifeEvent>().ToTable("LifeEvents").HasOne<Celebrity>().WithMany().HasForeignKey(p => p.CelebrityId);
            modelBuilder.Entity<LifeEvent>().Property(p => p.CelebrityId).IsRequired();
            modelBuilder.Entity<LifeEvent>().Property(p => p.Date);
            modelBuilder.Entity<LifeEvent>().Property(p => p.Description).HasMaxLength(256);
            modelBuilder.Entity<LifeEvent>().Property(p => p.ReqPhotoPath).HasMaxLength(256);
            base.OnModelCreating(modelBuilder);
        }
    }

    public class Init
    {
        static string connstring = String.Empty;
        public Init() { }
        public Init(string conn) { connstring = conn; }
        public static void Execute(bool delete = true, bool create = true)
        {
            Context context = new Context(connstring);
            if (delete) context.Database.EnsureDeleted(); // если есть БД, то она удаляется
            if (create) context.Database.EnsureCreated(); // если нет БД, то содается
            Func<string, string> puri = (string f) => $"{f}";
            { //1

                Celebrity c = new Celebrity() { FullName = "Noam Chomsky", Nationality = "US", ReqPhotoPath = puri("Chomsky.jpg") };
                LifeEvent l1 = new LifeEvent() { CelebrityId = 1, Date = new DateTime(1928, 12, 7), Description = "Дaта рождения", ReqPhotoPath = null };
                LifeEvent l2 = new LifeEvent()
                {
                    CelebrityId = 1,
                    Date = new DateTime(1955, 1, 1),
                    Description = "Издание книги \"Логическая структура лингвистической теории\"",
                    ReqPhotoPath = null
                };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(l1);
                context.LifeEvents.Add(l1);
            }
            { //2

                Celebrity c = new Celebrity() { FullName = "Tim Berners-Lee", Nationality = "UK", ReqPhotoPath = puri("Berners-Lee.jpg") };
                LifeEvent l1 = new LifeEvent() { CelebrityId = 2, Date = new DateTime(1955, 6, 8), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent l2 = new LifeEvent()
                {
                    CelebrityId = 2,
                    Date = new DateTime(1989, 6, 8),
                    Description =
                    "В CERN предложил \"гиппертекстовый проект\"",
                    ReqPhotoPath = null
                };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(l1);
                context.LifeEvents.Add(l2);
            }
            //3

            { //3
                Celebrity c = new Celebrity() { FullName = "Edgar Codd", Nationality = "US", ReqPhotoPath = puri("Codd.jpg") };
                LifeEvent l1 = new LifeEvent() { CelebrityId = 3, Date = new DateTime(1923, 8, 23), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent l2 = new LifeEvent() { CelebrityId = 3, Date = new DateTime(2003, 4, 18), Description = "Дата смерти", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(l1);
                context.LifeEvents.Add(l2);
            }
            { //4

                Celebrity c = new Celebrity() { FullName = "Donald Knuth", Nationality = "US", ReqPhotoPath = puri("Knuth.jpg") };
                LifeEvent l1 = new LifeEvent() { CelebrityId = 4, Date = new DateTime(1938, 1, 10), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent l2 = new LifeEvent() { CelebrityId = 4, Date = new DateTime(1974, 1, 1), Description = "Премия Тьорингa", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(l1);
                context.LifeEvents.Add(l2);
            }
            { //5
                Celebrity c = new Celebrity() { FullName = "Linus Torvalds", Nationality = "US", ReqPhotoPath = puri("Linus.jpg") };
                LifeEvent l1 = new LifeEvent()
                {
                    CelebrityId = 5,
                    Date = new DateTime(1969, 12, 28),
                    Description = "Дата рождения. Финляндия.",
                    ReqPhotoPath = null
                };
                LifeEvent l2 = new LifeEvent()
                {
                    CelebrityId = 5,
                    Date = new DateTime(1991, 9, 17),
                    Description = "Выложил исходный код OS Linus (версии 0.01)",
                    ReqPhotoPath = null
                };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(l1);
                context.LifeEvents.Add(l2);
            }
            { //6
                Celebrity c = new Celebrity() { FullName = "John Neumann", Nationality = "US", ReqPhotoPath = puri("Neumann.jpg") };
                LifeEvent event11 = new LifeEvent() { CelebrityId = 6, Date = new DateTime(1903, 12, 28), Description = "Дата рождения. Венгрия", ReqPhotoPath = null };
                LifeEvent event12 = new LifeEvent() { CelebrityId = 6, Date = new DateTime(1957, 2, 8), Description = "Дата смерти", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(event11);
                context.LifeEvents.Add(event12);
            }
            { //7
                Celebrity c = new Celebrity() { FullName = "Edsger Dijkstra", Nationality = "NL", ReqPhotoPath = puri("Dijkstra.jpg") };
                LifeEvent event11 = new LifeEvent() { CelebrityId = 7, Date = new DateTime(1930, 12, 28), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent event12 = new LifeEvent() { CelebrityId = 7, Date = new DateTime(2002, 8, 6), Description = "Дата смерти", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(event11);
                context.LifeEvents.Add(event12);
            }
            { //8
                Celebrity c = new Celebrity() { FullName = "Ada Lovelace", Nationality = "UK", ReqPhotoPath = puri("Lovelace.jpg") };
                LifeEvent event11 = new LifeEvent() { CelebrityId = 8, Date = new DateTime(1852, 11, 27), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent event12 = new LifeEvent() { CelebrityId = 8, Date = new DateTime(1815, 12, 10), Description = "Дата смерти", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(event11);
                context.LifeEvents.Add(event12);
            }
            { //9
                Celebrity c = new Celebrity() { FullName = "Charles Babbage", Nationality = "UK", ReqPhotoPath = puri("Babbage.jpg") };
                LifeEvent event11 = new LifeEvent() { CelebrityId = 9, Date = new DateTime(1791, 12, 26), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent event12 = new LifeEvent() { CelebrityId = 9, Date = new DateTime(1871, 10, 18), Description = "Дата смерти", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(event11);
                context.LifeEvents.Add(event12);
            }
            { //10
                Celebrity c = new Celebrity() { FullName = "Andrew Tanenbaum", Nationality = "NL", ReqPhotoPath = puri("Tanenbaum.jpg") };
                LifeEvent event11 = new LifeEvent() { CelebrityId = 10, Date = new DateTime(1944, 3, 16), Description = "Дата рождения", ReqPhotoPath = null };
                LifeEvent event12 = new LifeEvent() { CelebrityId = 10, Date = new DateTime(1987, 1, 1), Description = "Создал OS MINIX - бесплатную Unix-подобную систему", ReqPhotoPath = null };
                context.Celebrities.Add(c);
                context.LifeEvents.Add(event11);
                context.LifeEvents.Add(event12);
            }
            context.SaveChanges();

        }
    }
}
