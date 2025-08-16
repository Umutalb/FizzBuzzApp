using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzzApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-----Welcome to FizzBuzz!-----");
            for (int i = 1; i <= 100; i++)
            {
                if (i % 15 == 0)
                    Console.WriteLine($"FizzBuzz -> {i}");

                else if (i % 3 == 0)
                    Console.WriteLine($"Fizz -> {i}");

                else if (i % 5 == 0)
                    Console.WriteLine($"Buzz -> {i}");

                else 
                    Console.WriteLine(i);
            }
            Console.WriteLine("\nProgram completed. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
