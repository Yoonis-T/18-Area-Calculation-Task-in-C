using System;


namespace _18___Area_Calculation_Task_in_C_
{
    internal class Program
    {
        // Funktionen som räknar ut arean
        static double CalculateArea(double width, double height)
        {
            return (width * height) / 2;
        }

        static void Main()
        {
            // Frågar användaren om bredd och höjd
            Console.Write("Enter the width of the triangle: ");
            double width = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the height of the triangle: ");
            double height = Convert.ToDouble(Console.ReadLine());

            // Anropar funktionen
            double area = CalculateArea(width, height);

            // Skriver ut resultatet
            Console.WriteLine($"The area of the triangle is {area}");
        }
    }
}