using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OOP_Lab12
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Тест метода GetDiskInfo()");
                TASDiskInfo.GetDiskInfo();
                Console.WriteLine("\n\nТест метода GetFileInfo()");
                TASFileInfo.GetFileInfo("C:\\Users\\comp\\Downloads\\12_Потоки_файловая система.pdf");
                Console.WriteLine("\n\nТест метода GetDirInfo()");
                TASDirInfo.GetDirInfo("C:\\BELSTU\\Course2-1\\ООП");
                Console.WriteLine("\n\nТест метода GetFilesAndFoulders()");
                TASFileManager.GetFilesAndFoulders("..\\net8.0");
                Console.WriteLine("\n\nТест метода CreateCopyOfFile()");
                TASFileManager.CreateCopyOfFile("..\\net8.0\\TASInspect\\TASdirinfo.txt");
                Console.WriteLine("\n\nТест метода Remove()");
                TASFileManager.Remove("..\\net8.0\\TASInspect\\TASdirinfo.txt");
                Console.WriteLine("\n\nСоздание директория TASFiles");
                TASFileManager.CreateDirectory("..\\net8.0", "TASFiles");
                Console.WriteLine("\n\nКопирование файлов с расширением .dll и .exe в директорию TASFiles");
                TASFileManager.ReplaceTo("..\\net8.0", "TASFiles", ".dll", ".exe");
                Console.WriteLine("\n\nУпаковка в zip-архив TASFiles");
                TASFileManager.CreateZip("TASFiles");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}