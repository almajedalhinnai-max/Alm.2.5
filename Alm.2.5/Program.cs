using System;
namespace Session2Tasks
{
    class Task5
    {
        static void Main(string[] args)
        {
            // task 5: secret guessing game
            int secret = 42;
            int guess;
            int tries = 0;

            do
            {
                Console.Write("Guess the secret number: ");
                guess = int.Parse(Console.ReadLine());
                tries++;

                if (guess > secret)
                {
                    Console.WriteLine("Too high");
                }
                else if (guess < secret)
                {
                    Console.WriteLine("Too low");
                }
                else
                {
                    Console.WriteLine("Correct! It took you " + tries + " attempts.");
                }
            } while (guess != secret);
        }
    }
}