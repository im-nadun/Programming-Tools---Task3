using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    // Main class of the program
    internal class Program
    {
        
        // Delegate declaration matching arithmetic methods
        delegate double matematics(double a, double b);

        // Methods for basic mathematical operations
        static double Sum(double a, double b) => a + b;
        static double Sub(double a, double b) => a - b;
        static double Mul(double a, double b) => a * b;
        static double Div(double a, double b) => a / b;

        // Helper: read an int option with validation
        static bool TryReadInt(string prompt, out int value)
        {
            value = 0;
            Console.Write(prompt);
            var s = Console.ReadLine();
            return int.TryParse(s, out value);
        }

        // Helper: read a double with validation
        static double ReadDouble(string prompt)
        {
            double val;
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (double.TryParse(s, out val))
                    return val;
                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        // Main method to execute the program
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Enter 0 to exit");
                Console.WriteLine("Enter 1 for sum");
                Console.WriteLine("Enter 2 for sub");
                Console.WriteLine("Enter 3 for mult");
                Console.WriteLine("Enter 4 for div");
                Console.WriteLine();

                // Declaring a delegate variable to hold the selected operation
                matematics del = null;

                if (!TryReadInt("Select your option: ", out int option))
                {
                    Console.WriteLine("Invalid input. Please enter a number corresponding to the menu.");
                    continue;
                }

                if (option == 0)
                {
                    Console.WriteLine("Exiting...");
                    break;
                }
                else if (option == 1)
                {
                    del = Sum;
                }
                else if (option == 2)
                {
                    del = Sub;
                }
                else if (option == 3)
                {
                    del = Mul;
                }
                else if (option == 4)
                {
                    del = Div;
                }
                else
                {
                    Console.WriteLine("Invalid option. Please select a valid menu item.");
                    continue;
                }

                if (del != null)
                {
                    double num1 = ReadDouble("Enter first number: ");
                    double num2;

                    if (option == 4) // division: prevent division by zero
                    {
                        while (true)
                        {
                            num2 = ReadDouble("Enter second number (non-zero): ");
                            if (num2 == 0)
                            {
                                Console.WriteLine("Cannot divide by zero. Please enter a non-zero number.");
                                continue;
                            }
                            break;
                        }
                    }
                    else
                    {
                        num2 = ReadDouble("Enter second number: ");
                    }

                    double result = del(num1, num2);
                    Console.WriteLine($"Result: {result}");
                }
            }
        }
    }
}
