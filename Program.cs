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
        // Methods for basic mathematical operations
        static double Sum(double a, double b) => a + b;
        static double Sub(double a, double b) => a - b;
        static double Mul(double a, double b) => a * b;
        static double Div(double a, double b) => a / b;

        // Main method to execute the program
        static void Main(string[] args)
        {
            // Displaying options to the user
            Console.WriteLine("Enter 1 for sum");
            Console.WriteLine("Enter 2 for sub");
            Console.WriteLine("Enter 3 for mult");
            Console.WriteLine("Enter 4 for div");
            Console.WriteLine();

            // Declaring a delegate variable to hold the selected operation
            matematics del = null;

            Console.Write("Select your option: ");
            int option = Convert.ToInt32(Console.ReadLine());

            // Assigning the appropriate method to the delegate based on user input
            if (option == 1)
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
            // Handling invalid options
            else
            {
                Console.WriteLine("Invalid option");
                return;
            }

            // Checking if the delegate is assigned and performing the selected operation
            if (del != null)
            {
                Console.Write("Enter first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                double result = del(num1, num2);
                Console.WriteLine($"Result: {result}");
            }
        }
    }
    // Delegate type definition for mathematical operations
    public delegate double matematics (double a, double b);
}
