using MyZachet.Core.DTOs;
using MyZachet.DAL;
using System.Reflection;

namespace MyZachet.UIconsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
        ////Just filling database
        //new CarRepository().AddSizecat(new SizecatDTO() { Sizecat = "Паркетник", Sizecatcomment = "Легковая машина средних размеров" });
        //new CarRepository().AddSizecat(new SizecatDTO() { Sizecat = "Внедорожник", Sizecatcomment = "Большая машина. Сюда же относятся минивэны, автобусы, газели" });
        //new CarRepository().AddCarmodel(new CarmodelDTO() { Manufacturer = "Лада", Model = "Веста", Sizecatid = 1 });
        //new CarRepository().AddCarmodel(new CarmodelDTO() { Manufacturer = "Дэу", Model = "Матиз", Sizecatid = 1 });
        //new CarRepository().AddCarmodel(new CarmodelDTO() { Manufacturer = "Ниссан", Model = "Кашкай", Sizecatid = 2 });
        //new CarRepository().AddCarmodel(new CarmodelDTO() { Manufacturer = "Тойота", Model = "Ландкрузер", Sizecatid = 3 });
        //new CarRepository().AddCarmodel(new CarmodelDTO() { Manufacturer = "Мерседес", Model = "Гелендваген", Sizecatid = 3 });
        ///*
        start: Console.Clear();
            int id = 0;
            int sizeid = 0;
            string manufacturer = "";
            string model = "";
            Console.WriteLine("Choose your destiny!\n1 - INSERT car size, 2 - INSERT car model, 3 - SELECT all sizes,4 - SELECT car model by id,\n5 - UPDATE car model, 6 - some strange query with JOIN(as a placeholder for now),\n7 - DELETE car model. By ID. That's it. Go on, do it, you, monster." );
            string? choice = Console.ReadLine();
            switch (choice) //I know labels and gotos is terrible (why, though? it was mainstream in qbasic))), I did it for faster testing
            {
                case "1":
                    Console.WriteLine("\nPlease write size category");
                    string size = Console.ReadLine();
                    if (size == null || size.Length == 0)
                    {
                        Console.WriteLine("Achtung! Size category non-nullable!"); return;
                    }
                    else {
                        Console.WriteLine("\nPlease write comment (optional)");
                        string? comment = Console.ReadLine();
                        new CarRepository().AddSizecat(new SizecatDTO() { Sizecat = size, Sizecatcomment = comment });
                        Console.ReadLine();
                        goto start; }
                case "2":
                    Console.WriteLine("\nPlease write car manufacturer");
                    manufacturer = Console.ReadLine();
                    Console.WriteLine("\nPlease write car model");
                    model = Console.ReadLine();
                    Console.WriteLine("\nPlease choose car size, where (there will be SELECT result as dropdown, aaand validation, etc, etc. Just trying to finish it in time");
                    sizeid = Convert.ToInt32(Console.ReadLine());
                    new CarRepository().AddCarmodel(new CarmodelDTO() { Manufacturer = manufacturer, Model = model, Sizecatid = sizeid });
                    Console.ReadLine();
                    goto start;
                case "3":
                    List<SizecatDTO> s = new CarRepository().GetAllSizes();
                    foreach (SizecatDTO i in s) Console.WriteLine(i.Sizecat + " " + i.Sizecatcomment);
                    Console.ReadLine();
                    goto start;
                case "4":
                    Console.WriteLine("\nPlease enter car model ID");
                    id = Convert.ToInt32(Console.ReadLine());
                    CarmodelDTO c = new CarRepository().GetCarById(id);
                    Console.WriteLine(c.Manufacturer + " " + c.Model + " " + c.Sizecatid);
                    Console.ReadLine();
                    goto start;
                case "5":
                    Console.WriteLine("\nPlease enter car model ID for updating");
                    id = Convert.ToInt32(Console.ReadLine());
                    CarmodelDTO cup = new CarRepository().GetCarById(id);
                    Console.WriteLine(cup.Id + " "+ cup.Manufacturer + " " + cup.Model + " " + cup.Sizecatid);
                    Console.WriteLine("\nPlease enter new values");
                    cup.Manufacturer = Console.ReadLine();
                    cup.Model = Console.ReadLine();
                    cup.Sizecatid = Convert.ToInt32(Console.ReadLine());
                    new CarRepository().UpdateCar(cup);
                    Console.ReadLine();
                    goto start;
                case "6":
                    var soso = new CarRepository().GetAllCarsWithSize();
                    foreach (CarmodelDTO i in soso)
                    {
                        Console.WriteLine(i.Id + " " + i.Manufacturer + " " + i.Model/* + " " + i.Sizecats*/); //ok, i have a question, how do I put this list in list to console?
                    }
                    Console.ReadLine();
                    goto start;
                case "7":
                    Console.WriteLine("\nPlease enter car model ID for CRUELLY DELETING");
                    id = Convert.ToInt32(Console.ReadLine());
                    new CarRepository().DeleteCar(id);
                    Console.WriteLine($"\nSomething terrible happened! Car model with id " + id + " was deleted! Happy now?! How could you...");
                    Console.ReadLine();
                    goto start;
                default:
                    return;

            }//*/
        }
    }
}
