using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7AIGeneratedApp
{

    // --------------------------------------------------------------
    // Core game logic – completely independent of any UI.
    // --------------------------------------------------------------
    public class WordGame
    {
        // Public read‑only property exposing the currently scrambled word.
        public string ScrambledWord { get; private set; } = string.Empty;

        // Private field storing the original (unscrambled) word.
        private string _originalWord = string.Empty;

        // List of candidate words – you can extend this as you wish.
        private readonly List<string> _wordPool = new()
        {
            "apple", "banana", "cherry", "orange", "grape",
            "peach", "mango", "lemon", "papaya", "kiwi"
        };

        // Random number generator – shared across methods.
        private readonly Random _rng = new();

        /// Starts a fresh round: selects a random word and creates a shuffled version.
        public void StartNewRound()
        {
            // 1️⃣ Pick a random word from the pool.
            _originalWord = _wordPool[_rng.Next(_wordPool.Count)];

            // 2️⃣ Shuffle its characters.
            ScrambledWord = Shuffle(_originalWord);
        }

        /// Checks whether the supplied guess matches the original word (case‑insensitive).
        public bool CheckGuess(string guess)
        {
            // Normalise both strings to lower case for a case‑insensitive comparison.
            return string.Equals(guess, _originalWord, StringComparison.OrdinalIgnoreCase);
        }

        // --------------------------------------------------------------------
        // Helper: Fisher–Yates shuffle – unbiased random permutation of chars.
        // --------------------------------------------------------------------
        private string Shuffle(string input)
        {
            // Convert the string into a mutable char array.
            char[] chars = input.ToCharArray();

            // Perform in‑place Fisher–Yates shuffle.
            for (int i = chars.Length - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars);
        }
    }
}
