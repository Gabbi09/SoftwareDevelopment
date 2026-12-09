using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaravansHomework
{
    public class Caravan
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public bool IsAvailable { get; set; }

        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
        {
            Id = id;
            Model = model;
            MinGuests = minGuests;
            MaxGuests = maxGuests;
            IsAvailable = isAvailable;
        }


        public void PrintInfo()
        {
            //Console.WriteLine("=== Информация за караваната ==="); 
            //Console.WriteLine($"ID: {Id}");
            //Console.WriteLine($"Модел: {Model}");
            //Console.WriteLine($"Минимален брой гости: {MinGuests}");
            //Console.WriteLine($"Максимален брой гости: {MaxGuests}");
            //Console.WriteLine($"Свободна: {IsAvailable}");
        }


        public bool CanAccommodate(int guests)
        {
            if (guests >= MinGuests && guests <= MaxGuests)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Reserve()
        {
            if (IsAvailable == true)
            {
                IsAvailable = false;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Release()
        {
            IsAvailable = true;
        }
    }
}
