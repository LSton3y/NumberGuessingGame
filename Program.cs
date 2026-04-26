using System;
namespace NumberGuessingGame
{
    enum Level
    {
        EASY = 10,
        MEDIUM = 50,
        HARD = 100

    }

    class NumberGuessingGame
    {
        private readonly int min;
        private readonly int max;

        private readonly Level level;
        private readonly Random rand = new Random();

        public NumberGuessingGame(Level level)
        {
            this.level = level;
            min = 1;
            max = (int) level;
        }


        // Gets the guess from the player
        private int GetGuess()
        {
            int guess;
            while (true)
            {
                // Handles input
                Console.Write("Enter your guess: ");

                if (int.TryParse(Console.ReadLine(), out guess))
                {
                    return guess;
                }

                Console.WriteLine("Must be a number!");
            }
        }

        // Checks if guess is valid
        private bool CheckGuess(int guess)
        {
            // Checks if guess is in correct range
            if (guess < min || guess > max)
            {
                Console.WriteLine($"Please enter a number between {min} and {max}.");
                return false;
            }

            return true;
        }


        public void PlayGame()
        {
            // Initialises variables
            int num = rand.Next(min, max + 1);
            int guess;

            Console.WriteLine($"Difficulty: {level}");
            Console.WriteLine($"Guess my number between {min} and {max}!");

            int attempts = 0;
            do
            {
                guess = GetGuess();          
                if (!CheckGuess(guess)) 
                {
                    continue;
                }
                
                // Provides hints based on guess
                if (guess > num)
                {
                    Console.WriteLine("Too high!");
                }
                else if (guess < num)
                {
                    Console.WriteLine("Too low!");
                }

                attempts++; // Increases amount of attempts

            } 
            while (guess != num);

            Console.WriteLine($"Correct! My number was {num}!");
            Console.WriteLine($"It took you {attempts} tries");
        }
    }


    class Program
    {
        static Level GetDifficulty()
        {
            while (true)
            {
                Console.Write("Enter difficulty: EASY (1), MEDIUM (2), HARD (3): ");

                switch (Console.ReadLine())
                {
                    case ("1"):
                        return Level.EASY;
                    
                    case ("2"):
                        return Level.MEDIUM;

                    case ("3"):
                        return Level.HARD;

                    default:
                        Console.WriteLine("Must enter 1, 2 or 3!");
                        break;
                }
            }
        }

        static void Main()
        {
            Level level = GetDifficulty();       
            NumberGuessingGame game = new NumberGuessingGame(level);
            game.PlayGame();
        }
    }
}