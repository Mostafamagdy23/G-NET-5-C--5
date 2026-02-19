using System;
namespace ConsoleApp3
{
    internal class Program
    {

        enum DayOfWeekCustom
        {
            Saturday,
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday
        }
        static void Main(string[] args)
        {
            static void DayEnumDemo()
            {
                Console.Write("Enter a day number (0-6): ");
                int num = int.Parse(Console.ReadLine());

                DayOfWeekCustom day = (DayOfWeekCustom)num;
                Console.WriteLine($"Day: {day}");

                switch (day)
                {
                    case DayOfWeekCustom.Saturday:
                    case DayOfWeekCustom.Sunday:
                        Console.WriteLine("It's the Weekend");
                        break;
                    default:
                        Console.WriteLine("It's a Workday");
                        break;
                }
            }

        }
    }
}
