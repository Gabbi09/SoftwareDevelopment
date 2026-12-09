using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaravansHomework
{
    internal class Program
    {
        static Caravan FindById(List<Caravan> caravans, int id)
        {
            foreach (Caravan caravan in caravans)
            {
                if (caravan.Id == id)
                {
                    return caravan;
                }
            }

            return null;
        }

        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        {
            List<Caravan> availableCaravans = new List<Caravan>();

            foreach (Caravan caravan in caravans)
            {
                if (caravan.IsAvailable == true)
                {
                    availableCaravans.Add(caravan);
                }
            }

            return availableCaravans;
        }
        static void Main(string[] args)
        //Test Github
        {
            Caravan Caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan Caravan2 = new Caravan(2, "Mini", 1, 2, true);

            //Console.WriteLine(Caravan1); 

            Console.WriteLine("=== Каравана 1 ===");
            Console.WriteLine($"ID: {Caravan1.Id}");
            Console.WriteLine($"Модел: {Caravan1.Model}");
            Console.WriteLine($"Минимален брой гости: {Caravan1.MinGuests}");
            Console.WriteLine($"Максимален брой гости: {Caravan1.MaxGuests}");
            Console.WriteLine($"Свободна: {Caravan1.IsAvailable}");

            Console.WriteLine();   

            Console.WriteLine("=== Каравана 2 ===");
            Console.WriteLine($"ID: {Caravan2.Id}");
            Console.WriteLine($"Модел: {Caravan2.Model}");
            Console.WriteLine($"Минимален брой гости: {Caravan2.MinGuests}");
            Console.WriteLine($"Максимален брой гости: {Caravan2.MaxGuests}");
            Console.WriteLine($"Свободна: {Caravan2.IsAvailable}");


            Caravan1.PrintInfo();

            Console.WriteLine();

            Caravan2.PrintInfo();

            Caravan1.CanAccommodate(2);
            Caravan1.CanAccommodate(5);
            Caravan1.CanAccommodate(1);
            Caravan2.CanAccommodate(3);

            bool reserveResult1 = Caravan1.Reserve();

            Console.WriteLine("=== Първа резервация ===");
            Console.WriteLine($"Резeрвацията е направена: {reserveResult1}");

            Caravan1.PrintInfo();
            Caravan2.PrintInfo();

            Console.WriteLine();

            bool reserveResult2 = Caravan1.Reserve();

            Console.WriteLine("=== Втора резервация ===");
            Console.WriteLine($"Резeрвацията е направена: {reserveResult2}");

            Caravan1.PrintInfo();
            Caravan2.PrintInfo();

            Console.WriteLine();

            Caravan1.Release();

            Console.WriteLine("=== След освобождаване ===");

            Caravan1.PrintInfo();
            Caravan2.PrintInfo();

            Caravan Caravan3 = new Caravan(3, "Luxury", 2, 6, true);

            List<Caravan> caravans = new List<Caravan>();

            caravans.Add(Caravan1);
            caravans.Add(Caravan2);
            caravans.Add(Caravan3);

            Caravan found = FindById(caravans, 1);

            if (found == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                found.PrintInfo();

                bool reserveResult = found.Reserve();

                Console.WriteLine($"Резултат от резервацията: {reserveResult}");

                found.PrintInfo();
            }

            Console.WriteLine("=== Проверка на caravan1 ===");

            Caravan1.PrintInfo();
            Console.WriteLine("=== Търсене с ID = 99 ===");

            Caravan missing = FindById(caravans, 99);

            if (missing == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                missing.PrintInfo();

                bool result = missing.Reserve();

                Console.WriteLine($"Резултат: {result}");
            }


            Console.WriteLine("Въведете Id на караваната:");

            string inputId = Console.ReadLine();

            if (!int.TryParse(inputId, out int id))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (id <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan found1 = FindById(caravans, id);

                if (found1 == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    Console.WriteLine("Въведете брой гости:");

                    string inputGuests = Console.ReadLine();

                    if (!int.TryParse(inputGuests, out int guests))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guests <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положителен");
                    }
                    else
                    {
                        bool canAccommodate = found.CanAccommodate(guests);

                        Console.WriteLine($"Може ли караваната да настани {guests} гости: {canAccommodate}");
                    }



                }
            }

            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                Console.WriteLine("Свободни каравани:");

                foreach (Caravan caravan in availableCaravans)
                {
                    caravan.PrintInfo();
                }
            }

        }

    }
}
