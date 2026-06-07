using System;

namespace AreaofaTriangle
// Write a function that takes the base and height of a triangle and return its area.
{
    class AreaofaTriangle
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the base length of the triangle:");
            double baseLength = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter the height of the triangle:");
            double height = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"The area of the triangle is: {TriArea(baseLength, height)}");
        }

        static double TriArea(double baseLength, double height)
        {
            double area = (baseLength * height) / 2;
            return area;
        }
    }
}