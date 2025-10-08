namespace Lab7AIGeneratedApp
{
    // --------------------------------------------------------------
    // Entry point – only deals with user interaction.
    // --------------------------------------------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the game logic class.
            var game = new WordGame();

            // Initialise the game (pick a word and shuffle it).
            game.StartNewRound();

            // Show the scrambled word to the player.
            Console.WriteLine("=== Word Guessing Game ===");
            Console.WriteLine($"Scrambled word: {game.ScrambledWord}");
            Console.WriteLine("Try to guess the original word. Press ENTER after each guess.");

            // Loop until the player guesses correctly.
            while (true)
            {
                Console.Write("\nYour guess: ");
                string? guess = Console.ReadLine();

                // Defensive check – ignore empty input.
                if (string.IsNullOrWhiteSpace(guess))
                {
                    Console.WriteLine("Please type something.");
                    continue;
                }

                // Ask the game logic whether the guess is correct.
                if (game.CheckGuess(guess.Trim()))
                {
                    Console.WriteLine("\n🎉 Correct! Well done.");
                    break; // exit the loop – the round is over.
                }
                else
                {
                    Console.WriteLine("❌ Wrong guess – try again.");
                }
            }

            // Optionally pause before the console window closes.
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
