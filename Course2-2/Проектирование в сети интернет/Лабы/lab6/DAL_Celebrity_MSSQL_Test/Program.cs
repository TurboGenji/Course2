using DAL_Celebrity_MSSQL;

internal class Program
{
    private static void Main(string[] args)
    {
        string CS = @"Data source=LALL\SQLEXPRESS;Initial Catalog=LES01;TrustServerCertificate=true;Trusted_Connection=true;";
        Init init = new Init(CS);
        Init.Execute(delete: true, create: true);

        Func<Celebrity, string> printC = (c) => $"Id = {c.Id}, FullName = {c.FullName}, Nationality = {c.Nationality}, ReqPhotoPath = {c.ReqPhotoPath}";
        Func<LifeEvent, string> printL = (l) => $"Id = {l.Id}, CelebrityId = {l.CelebrityId}, Date = {l.Date}, Description = {l.Description}, ReqPhotoPath = {l.ReqPhotoPath}";
        Func<string, string> puri = (string f) => $"{f}";

        using (IRepository repo = Repository.Create(CS))
        {
            // Вывод всех знаменитостей
            Console.WriteLine("------ GetAllCelebrities()");
            repo.GetAllCelebrities().ForEach(celebrity => Console.WriteLine(printC(celebrity)));

            // Вывод всех событий жизни
            Console.WriteLine("-- GetAllLifeEvents()");
            repo.GetAllLifeEvents().ForEach(life => Console.WriteLine(printL(life)));

            // Добавление знаменитости
            Console.WriteLine("------ AddCelebrity()");
            Celebrity c = new Celebrity { FullName = "Albert Einstein", Nationality = "DE", ReqPhotoPath = puri("Einstein.jpg") };
            if (repo.AddCelebrity(c)) Console.WriteLine($"OK: AddCelebrity: {printC(c)}");
            else Console.WriteLine($"ERROR: AddCelebrity: {printC(c)}");

            // Добавление второй знаменитости
            Console.WriteLine("------ AddCelebrity()");
            Celebrity c2 = new Celebrity { FullName = "Samuel Huntington", Nationality = "US", ReqPhotoPath = puri("Huntington.jpg") };
            if (repo.AddCelebrity(c2)) Console.WriteLine($"OK: AddCelebrity: {printC(c2)}");
            else Console.WriteLine($"ERROR: AddCelebrity: {printC(c2)}");

            // Удаление знаменитости
            Console.WriteLine("------ DelCelebrity()");
            int? id = repo.GetCelebrityIdByName("Einstein");
            if (id > 0)
                Console.WriteLine($"OK: DelCelebrity: {id}");
            else
                Console.WriteLine($"ERROR: GetCelebrityIdByName");

            // Обновление знаменитости
            Console.WriteLine("------ UpdCelebrity()");
            id = repo.GetCelebrityIdByName("Huntington");
            if (id > 0)
            {
                Celebrity? c3 = repo.GetCelebrityById(Convert.ToInt32(id));
                if (c3 != null)
                    Console.WriteLine($"OK: UpdCelebrity: {printC(c3)}");
                else
                    Console.WriteLine($"ERROR: GetCelebrityById: {id}");
            }
            else
                Console.WriteLine($"ERROR: GetCelebrityIdByName");

            // Добавление события жизни
            Console.WriteLine("------ AddLifeevent()");
            if ((id = repo.GetCelebrityIdByName("Huntington")) > 0)
            {
                LifeEvent event1 = new LifeEvent { CelebrityId = Convert.ToInt32(id), Date = new DateTime(1944, 3, 16), Description = "Дата рождения", ReqPhotoPath = null };
                if (repo.AddLifeEvent(event1) != null)
                    Console.WriteLine($"OK: AddLifeevent: {printL(event1)}");
                else
                    Console.WriteLine($"ERROR: AddLifeevent: {printL(event1)}");
            }

            // Удаление события жизни
            Console.WriteLine("------ DelLifeevent()");
            int eventId = 22;
            if (repo.DelLifeEvent(eventId))
                Console.WriteLine($"OK: DelLifeevent: {eventId}");
            else
                Console.WriteLine($"ERROR: DelLifeevent: {eventId}");

            // Обновление события жизни
            Console.WriteLine("-- UpdLifeevent()");
            int lifeEventId = 23;
            LifeEvent? lifeEvent = repo.GetLifeEventById(lifeEventId);
            if (lifeEvent != null)
            {
                lifeEvent.Description = "Дата смерти";
                if (repo.UpdLifeEvent(lifeEventId, lifeEvent))
                    Console.WriteLine($"OK: UpdLifeevent: {lifeEventId}, {printL(lifeEvent)}");
                else
                    Console.WriteLine($"ERROR: UpdLifeevent: {lifeEventId}, {printL(lifeEvent)}");
            }

            // Получение событий жизни по Id знаменитости
            Console.WriteLine("-- GetLifeEventsByCelebrityId");
            if ((id = repo.GetCelebrityIdByName("Huntington")) > 0)
            {
                Celebrity? c4 = repo.GetCelebrityById(Convert.ToInt32(id));
                if (c4 != null)
                    repo.GetLifeEventsByCelebrityId(c4.Id).ForEach(l => Console.WriteLine(printL(l)));
                else
                    Console.WriteLine($"ERROR: GetLifeEventsByCelebrityId: {id}");
            }
            else
                Console.WriteLine($"ERROR: GetCelebrityIdByName");

            // Получение знаменитости по LifeEventId
            Console.WriteLine("------ GetCelebrityByLifeEventId");
            if ((id = 23) > 0)
            {
                Celebrity? celebrity = repo.GetCelebrityByLifeEventId(Convert.ToInt32(id));
                if (celebrity != null)
                    Console.WriteLine($"OK: {printC(celebrity)}");
                else
                    Console.WriteLine($"ERROR: GetCelebrityByLifeeventId: {id}");
            }

            Console.WriteLine("------ Done ------");
        }

        Console.ReadKey();
    }
}
