using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RectangleHomework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle first = new Rectangle(3, 4);
            Rectangle second = new Rectangle(5, 2);

            int area1 = first.GetArea();
            int area2 = second.GetArea();

            Console.WriteLine("Начални лица:");
            Console.WriteLine(area1);
            Console.WriteLine(area2);

            first.Resize(6, 3);

            Console.WriteLine("\nСлед Resize(6, 3):");
            Console.WriteLine("Първи правоъгълник: " + first.GetArea());
            Console.WriteLine("Втори правоъгълник: " + second.GetArea());

            bool result = first.Resize(0, 7);

            Console.WriteLine("\nРезултат от Resize(0, 7): " + result);
            Console.WriteLine("Размери на първия правоъгълник: "
                + first.Width + " x " + first.Height);
        }
    }
}
