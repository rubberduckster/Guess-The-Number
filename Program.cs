using System;
using System.Net.Http.Headers;
using System.Numerics;

namespace Guess_the_number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string retry;
            do
            {
                Console.WriteLine("Guess a number between 1-10, and see if we match.\nI've thought of one, what is your guess?");
                Random rnd = new Random();
                int number = rnd.Next(1, 10);
                int guess;

                while (true)
                {
                    Console.Write("Input: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out guess))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input! Please enter a number.");
                    }
                }

                if (guess == number)
                {
                    Console.WriteLine("You guessed correctly!\n");
                }
                else
                {
                    Console.WriteLine("You guessed wrong. The number was {0}\n", number);
                }

                do
                {
                    Console.WriteLine("Do you wanna do another?\nType [Y for YES | N for NO]");
                    Console.Write("Input: ");
                    retry = Console.ReadLine().Trim().ToLower();

                    if (retry != "y" && retry != "n")
                    {
                        Console.WriteLine("Invalid input");
                    }

                    Console.WriteLine("");

                } while (retry != "y" && retry != "n");

            } while (retry == "y");
        }
    }
}
