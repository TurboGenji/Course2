namespace DAL_Celebrity
{
    public interface IRepository<T1, T2>: IMix<T1, T2>, ICelebrity<T1>, ILifeEvent<T2> { }
    public interface IMix<T1, T2>
    {
        List<T2> GetLifeEventsByCelebrityId(int celebrityId);
        T1? GetCelebrityByLifeEventId(int lifeeventid);
    }
    public interface ICelebrity<T>
    {
        List<T> GetAllCelebrities();
        T? GetCelebrityById(int Id);
        bool DelCelebrity(int id);
        bool AddCelebrity(T celebrity);
        bool UpdCelebrity(int id, T celebrity);
        int? GetCelebrityIdByName(string name);
    }
    public interface ILifeEvent<T>
    {
        List<T> GetAllLifeEvents();
        T? GetLifeEventById(int id);
        bool DelLifeEvent(int id);
        bool AddLifeEvent(T lifeEvent);
        bool UpdLifeEvent(int id, T lifeEvent);
    }
}
