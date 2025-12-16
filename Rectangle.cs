using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp2
{
    public class Rectangle
    {


        public static double CalculateArea(double width, double height)
        {
            if (width < 0 || height < 0)
            {
                throw new Exception("negativ szam nem lehet");
            }

            return width * height;
        }
    }
    static void Main(string[] args)
    {
        Console.Write("téglalap szélessége ");
        double width = Convert.ToDouble(Console.ReadLine());

        Console.Write("A téglalap magassága: ");
        double height = Convert.ToDouble(Console.ReadLine());

        try
        {
            double area = Rectangle.CalculateArea(width, height);
            Console.WriteLine($"a téglalap területe: {area}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hiba: {ex.Message}");
        }

        Console.ReadKey();
    }

}
