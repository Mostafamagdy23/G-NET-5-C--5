using System;
namespace ConsoleApp3
{
    internal class Program
    {

        //enum DayOfWeekCustom
        //{
        //    Saturday,
        //    Sunday,
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday
        //}
        //static void Main(string[] args)
        //{
        //    static void DayEnumDemo()
        //    {
        //        Console.Write("Enter a day number (0-6): ");
        //        int num = int.Parse(Console.ReadLine());

        //        DayOfWeekCustom day = (DayOfWeekCustom)num;
        //        Console.WriteLine($"Day: {day}");

        //        switch (day)
        //        {
        //            case DayOfWeekCustom.Saturday:
        //            case DayOfWeekCustom.Sunday:
        //                Console.WriteLine("It's the Weekend");
        //                break;
        //            default:
        //                Console.WriteLine("It's a Workday");
        //                break;

        //        }
        //    }

        //static void StudentGradesMatrix()
        //{
        //    int[,] grades = new int[3, 4];
        //    double total = 0;

        //    for (int i = 0; i < 3; i++)
        //    {
        //        Console.WriteLine($"Student {i + 1}:");
        //        int sum = 0;

        //        for (int j = 0; j < 4; j++)
        //        {
        //            Console.Write($"  Subject {j + 1}: ");
        //            grades[i, j] = int.Parse(Console.ReadLine());
        //            sum += grades[i, j];
        //        }

        //        double avg = sum / 4.0;
        //        total += avg;
        //        Console.WriteLine($"Average = {avg}");
        //    }

        //    Console.WriteLine($"Class Average = {total / 3}");
        //}


        //static double Add(double a, double b) => a + b;
        //static double Subtract(double a, double b) => a - b;
        //static double Multiply(double a, double b) => a * b;
        //static double Divide(double a, double b)
        //{
        //    if (b == 0)
        //    {
        //        Console.WriteLine("Cannot divide by zero");
        //        return 0;
        //    }
        //    return a / b;
        //}


        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }




    }
}
}
