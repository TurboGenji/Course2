using System.Text.Json;
using System.Collections.Generic;
using Microsoft.VisualBasic.FileIO;
namespace DAL003
{
    public class Celebrity
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string PhotoPath { get; set; }
        public Celebrity(int id, string Firstname, string Surname, string PhotoPath)
        {
            this.Id = id;
            this.Surname = Surname;
            this.PhotoPath = PhotoPath;
            this.Firstname = Firstname;
        }
    }
    interface IRepository : IDisposable
    {
        string BasePath { get; }
        Celebrity[] GetAllCelebrities();
        Celebrity? GetCelebrityById(int id);
        Celebrity[] GetCelebritiesBySurname(string surname);
        string? GetPhotoPathById(int id);
        int? AddCelebrity(Celebrity celebrity);
        bool DelCelebrityById(int id);
        int? UpdCelebrityById(int id, Celebrity celebrity);
        int SaveChanges();

    }
    public class Repository :IRepository
    {
        public void Dispose()
        {

        }
        public Celebrity[] photos;
        static public string JSONFileName = "Celebrities.json";
        public Repository()
        {
            string JSON = File.ReadAllText($"Photo/{JSONFileName}");
            this.photos = JsonSerializer.Deserialize<Celebrity[]>(JSON);
        }
        public int SaveChanges()
        {
            string JSON = File.ReadAllText($"Photo/{JSONFileName}");
            Celebrity[] temp = JsonSerializer.Deserialize<Celebrity[]>(JSON);
            File.WriteAllText($"Photo/{JSONFileName}", JsonSerializer.Serialize(this.photos));
            return this.photos.Length - temp.Length;
        }
        public string BasePath { get; private set; }
        public Celebrity[] GetAllCelebrities()
        {
            return this.photos;
        }
        public Celebrity? GetCelebrityById(int id)
        {
            foreach (Celebrity s in this.photos)
            {
                if (s.Id == id) return s;
            }
            return null;
        }
        public Celebrity[] GetCelebritiesBySurname(string Surname)
        {
            List<Celebrity> temp = new List<Celebrity>();
            foreach (Celebrity s in this.photos)
            {
                if (s.Surname == Surname) temp.Add(s);
            }
            return temp.ToArray();
        }
        public string? GetPhotoPathById(int id)
        {
            foreach (Celebrity s in this.photos)
            {
                if (s.Id == id) return s.PhotoPath;
            }
            return null;
        }
        public int? AddCelebrity(Celebrity c)
        {
            List<Celebrity> temp = new List<Celebrity>(this.photos);
            temp.Add(c);
            this.photos = temp.ToArray();
            return c.Id;
        }
        public bool DelCelebrityById(int id)
        {
            bool deleted = false;
            List<Celebrity> temp = new List<Celebrity>();
            foreach(Celebrity c in this.photos)
            { if (c.Id == id)
                {
                    deleted = true;
                    continue;
                }
                temp.Add(c);
            }
            return deleted;
        }
        public int? UpdCelebrityById(int id, Celebrity celebrity)
        {
            int index = 0;
            foreach (Celebrity c in this.photos)
            {
                if (c.Id == id) { break; }
                index++;
            }
            this.photos[index] = celebrity;
            if (index == this.photos.Length) return -1;
            return this.photos[index].Id;
        }
    }
}
