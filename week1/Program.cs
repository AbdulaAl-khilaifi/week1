using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            for (int i = 1; i < 10; i++)
            {
                Console.WriteLine(i);
            }
            */

            /*
            int num1, num2, sum;

            while (true)
            {
                Console.Write("enter the first number: ");
                num1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("enter the second number: ");
                num2 = Convert.ToInt32(Console.ReadLine());

                
                Console.WriteLine($"Sum = {num1 + num2}");

                if (sum > 100)
                {
                    Console.WriteLine("Sum is greater than 100. Program will stop.");
                    break;
                    */

            class CurrencyConverter
        {
           
            const double EXCHANGE_RATE = 1.5D;

            static double ConvertToDollars(double pounds)
            {
                return pounds * EXCHANGE_RATE;
            }

            static void Main()
            {
                Console.Write("enter the amount in pounds (£): ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double pounds))
                {
                    double dollars = ConvertToDollars(pounds);

                    Console.WriteLine($"£{pounds:F2} converts to ${dollars:F2} using a fixed exchange rate of {EXCHANGE_RATE} dollars per pound.");
                }
                else
                {
                    Console.WriteLine("invalid input. please enter a valid number.");
                }
            }
        }
    }
}
