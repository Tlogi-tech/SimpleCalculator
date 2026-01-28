using System;
using System.ComponentModel;
using System.Numerics;
using System.Threading.Channels;
using System.Xml.Serialization;
namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                //select what you want to do
                ShowMenu();

                Console.WriteLine("Choose an option");
                string choice = Console.ReadLine();

                if (choice == "5")
                {
                    Console.WriteLine("Calculator has shut down");
                    break;
                }

                Console.WriteLine("ENTER FIRST NUMBER");
                if (!double.TryParse(Console.ReadLine(), out double num1))
                {
                    Console.WriteLine("INVALID NUMBER");
                    continue;
                }
                Console.WriteLine("ENTER SECOND NUMBER ");
                if (!double.TryParse(Console.ReadLine(), out double num2))
                {
                    Console.WriteLine("INVALID NUMBER");
                    continue;
                }
                double result;

                switch (choice)

                {
                    //adding the numbers
                    case "1":
                        result = Add(num1, num2);
                        break;

                    //subtracting the numbers
                    case "2":
                        result = Subtract(num1, num2);
                        break;

                    //multiplying the numbers
                    case "3":
                        result = Multiply(num1, num2);
                        break;

                    //deviding the numbers
                    case "4":
                        if (num2 == 0)
                        {
                            Console.WriteLine("CANNOT DEVIDE BY ZERO ");
                            continue;
                        }
                        result = Divide(num1, num2);
                        break;

                    default:
                        Console.WriteLine("Invalid option");
                        continue;


                }
                Console.WriteLine($"Result: {result}");
            }

        }
        //showing the menu of the calculator
        static void ShowMenu()
        {
            Console.WriteLine("\n---TLOGI`S CALCULATOR");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("5. Exit");
        }

        //Math operations
        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double Divide(double a, double b) => a / b;


    }
}
     







