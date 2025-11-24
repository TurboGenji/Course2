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
    public class Repository : IDisposable
    {
        public void Dispose()
        {
            
        }
        public Celebrity[] photos;
        static public string JSONFileName = "Celebrities";
        public Repository()
        {
            string JSON = File.ReadAllText($"Photo/{JSONFileName}");
            this.photos = JsonSerializer.Deserialize<Celebrity[]>(JSON);
        }
        public void Save()
        {

            File.WriteAllText($"Photo/{JSONFileName}", JsonSerializer.Serialize(this.photos));
        }
        public string BasePath { get; private set; }
        public Celebrity[] getAllCelebrities()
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
    }
}
