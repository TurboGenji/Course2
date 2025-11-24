using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace OOP_Lab13
{
    class Program
    {
        static void Main(string[] args)
        {
            //1
            Warman Warman1 = new Warman("Name", 20);
            Warman Warman2 = new Warman("Name", 19);
            Warman Warman3 = new Warman("Name", 21);

            Console.WriteLine("Бинарная сериализация");
            CustomSerializer.Serialize("Warman1.bin", Warman1);

            Console.WriteLine("JSON сериализация");
            CustomSerializer.Serialize("Warman2.json", Warman2);

            Console.WriteLine("XML сериализация");
            CustomSerializer.Serialize("Warman3.xml", Warman3);

            Console.WriteLine("\n\nБинарная десериализация");
            CustomSerializer.Deserialize("Warman1.bin");

            Console.WriteLine("JSON десериализация");
            CustomSerializer.Deserialize("Warman2.json");

            Console.WriteLine("XML десериализация");
            CustomSerializer.Deserialize("Warman3.xml");


            //2

            XmlSerializer serializer = new XmlSerializer(typeof(List<Warman>));
            List<Warman> Warmans = new List<Warman>();
            Warmans.Add(Warman1);
            Warmans.Add(Warman2);
            Warmans.Add(Warman1);

            using (FileStream fs = new FileStream("Collection.xml", FileMode.Create))
            {
                serializer.Serialize(fs, Warmans);
            }

            Console.WriteLine("XML сериализация коллекции");
            using (FileStream fr = new FileStream("Collection.xml", FileMode.Open))
            {
                List<Warman> newLst = (List<Warman>)serializer.Deserialize(fr);
                foreach (var item in newLst)
                {
                    Console.WriteLine($"Десеарелизован: " + item.ToString());
                }
            }
            
            //3

            XmlDocument document = new XmlDocument(); // Создаем XML-документ
            document.Load("Collection.xml"); // Загружаем XML-документ из файла
            XmlNode xmlRoot = document.DocumentElement; // Получаем корневой элемент
            XmlNodeList allPlants = xmlRoot.SelectNodes("*"); // Получаем список всех узлов в документе
            foreach (XmlNode node in allPlants)
            {
                Console.WriteLine(node.InnerText);
            }

            XElement language;
            XElement name;
            XAttribute year;

            XDocument Lang = new XDocument();
            XElement root = new XElement("PL");

            language = new XElement("language");
            name = new XElement("name");
            name.Value = "C#";
            year = new XAttribute("year", "1998");
            language.Add(name);
            language.Add(year);
            root.Add(language);

            language = new XElement("language");
            name = new XElement("name");
            name.Value = "C++";
            year = new XAttribute("year", "1983");
            language.Add(name);
            language.Add(year);
            root.Add(language);

            language = new XElement("language");
            name = new XElement("name");
            name.Value = "Java";
            year = new XAttribute("year", "1995");
            language.Add(name);
            language.Add(year);
            root.Add(language);

            Lang.Add(root);
            Lang.Save("Lang.xml");


            Console.WriteLine("Введите год для поиска: ");
            string yearXML = Console.ReadLine();
            var allAlbums = root.Elements("language");

            foreach (var item in allAlbums)
            {
                if (item.Attribute("year").Value == yearXML)
                {
                    Console.WriteLine(item.Value);
                }
            }

            //4
            XDocument temp = new XDocument(
    new XElement("Warmans",
        new XElement("man",
            new XAttribute("name", "Alex"),
            new XAttribute("age", "19")),
        new XElement("man",
            new XAttribute("name", "Pavel"),
            new XAttribute("age", "20")),
        new XElement("man",
            new XAttribute("name", "Mat"),
            new XAttribute("age", "18"))
    ));
            var LINQ = temp.Descendants("man").
                Where(man => (string)man.Attribute("age") == "19").
                Select(man => man);
            foreach (var item in LINQ)
            {
                Console.WriteLine(item);
            }
        }
    }
}