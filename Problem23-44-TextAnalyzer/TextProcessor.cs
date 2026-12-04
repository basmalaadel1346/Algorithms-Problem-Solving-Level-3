using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace prob23
{
    internal class Program
    {
        private const int FrequencyTableSize = 128;

        public enum TextConversionMode
        {
            FirstLetterUppercase,
            FirstLetterLowercase,
            Titlecase,
            AllSentenceUppercase,
            AllSentenceLowercase,
            InvertSentenceCase
        }

        public enum LetterCaseFilter { Uppercase, Lowercase, AllLetters }

        public enum TrimMode { TrimStart, TrimEnd, TrimBoth }

        //  Validation and input 

        public static bool IsAsciiChar(char c) => char.IsAscii(c);

        public static bool IsAsciiText(string text) => text.All(IsAsciiChar);

        private static void EnsureValidText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Text cannot be null or empty.");
            if (!IsAsciiText(input))
                throw new ArgumentException("Only ASCII characters are allowed.");
        }

        private static string ReadLine(string prompt)
        {
            Console.WriteLine(prompt);
            return Console.ReadLine() ?? throw new EndOfStreamException("Input ended unexpectedly.");
        }

        public static string GetText(string prompt)
        {
            while (true)
            {
                string input = ReadLine(prompt);
                if (!string.IsNullOrWhiteSpace(input) && IsAsciiText(input))
                    return input;

                Console.WriteLine("Please enter non-empty ASCII text.");
            }
        }

        public static char GetCharacter(string prompt)
        {
            while (true)
            {
                string input = ReadLine(prompt);
                if (input.Length == 1 && IsAsciiChar(input[0]))
                    return input[0];

                Console.WriteLine("Please enter exactly one ASCII character.");
            }
        }

        public static T GetEnum<T>(string prompt) where T : struct, Enum
        {
            string options = string.Join(", ", Enum.GetNames<T>());
            while (true)
            {
                string input = ReadLine($"{prompt} ({options}):").Trim();
                string? name = Enum.GetNames<T>()
                    .FirstOrDefault(n => n.Equals(input, StringComparison.OrdinalIgnoreCase));
                if (name != null)
                    return Enum.Parse<T>(name);

                Console.WriteLine("Invalid option.");
            }
        }

        //  Text operations 

        public static string[] GetWords(string input)
        {
            EnsureValidText(input);
            return input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        }

        public static string GetFirstLetterOfEachWord(string input) =>
            new string(GetWords(input)
                .Select(word => word.FirstOrDefault(char.IsLetter))
                .Where(c => c != default(char))
                .ToArray());

        public static char InvertCase(char c) =>
            char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c);

        public static string ChangeCase(string input, TextConversionMode mode)
        {
            EnsureValidText(input);
            return mode switch
            {
                TextConversionMode.FirstLetterUppercase => ChangeWordStarts(input, char.ToUpperInvariant, c => c),
                TextConversionMode.FirstLetterLowercase => ChangeWordStarts(input, char.ToLowerInvariant, c => c),
                TextConversionMode.Titlecase => ChangeWordStarts(input, char.ToUpperInvariant, char.ToLowerInvariant),
                TextConversionMode.AllSentenceUppercase => input.ToUpperInvariant(),
                TextConversionMode.AllSentenceLowercase => input.ToLowerInvariant(),
                TextConversionMode.InvertSentenceCase => new string(input.Select(InvertCase).ToArray()),
                _ => throw new ArgumentOutOfRangeException(nameof(mode))
            };
        }

        private static string ChangeWordStarts(string input, Func<char, char> first, Func<char, char> rest)
        {
            var result = new StringBuilder(input.Length);
            bool isWordStart = true;
            foreach (char c in input)
            {
                result.Append(isWordStart ? first(c) : rest(c));
                isWordStart = char.IsWhiteSpace(c);
            }
            return result.ToString();
        }

        public static bool IsVowel(char c) => "aeiou".Contains(char.ToLowerInvariant(c));

        public static int CountLetters(string input, LetterCaseFilter filter)
        {
            EnsureValidText(input);
            return filter switch
            {
                LetterCaseFilter.Uppercase => input.Count(char.IsUpper),
                LetterCaseFilter.Lowercase => input.Count(char.IsLower),
                LetterCaseFilter.AllLetters => input.Count(char.IsLetter),
                _ => throw new ArgumentOutOfRangeException(nameof(filter))
            };
        }

        public static int[] GetCharacterFrequencies(string input)
        {
            EnsureValidText(input);
            var frequencies = new int[FrequencyTableSize];
            foreach (char c in input)
                frequencies[c]++;
            return frequencies;
        }

        public static char[] GetDistinctVowels(string input)
        {
            EnsureValidText(input);
            return input.Where(IsVowel).Select(char.ToLowerInvariant).Distinct().ToArray();
        }

        public static string Trim(string input, TrimMode mode)
        {
            EnsureValidText(input);
            return mode switch
            {
                TrimMode.TrimStart => input.TrimStart(),
                TrimMode.TrimEnd => input.TrimEnd(),
                TrimMode.TrimBoth => input.Trim(),
                _ => throw new ArgumentOutOfRangeException(nameof(mode))
            };
        }

        public static string JoinWords(IReadOnlyCollection<string> words, string separator)
        {
            if (words == null || words.Count == 0)
                throw new ArgumentException("Word list cannot be null or empty.");
            ArgumentNullException.ThrowIfNull(separator);
            return string.Join(separator, words);
        }

        public static string ReverseWordOrder(string input) =>
            string.Join(" ", GetWords(input).Reverse<string>());

        public static string ReplaceWord(string input, string oldWord, string newWord, bool matchCase = true)
        {
            EnsureValidText(input);
            EnsureValidText(oldWord);
            ArgumentNullException.ThrowIfNull(newWord);
            if (!IsAsciiText(newWord))
                throw new ArgumentException("Only ASCII characters are allowed.");

            string pattern = $@"(?<!\w){Regex.Escape(oldWord)}(?!\w)";
            RegexOptions options = matchCase ? RegexOptions.None : RegexOptions.IgnoreCase;
            options |= RegexOptions.CultureInvariant;

            return Regex.Replace(input, pattern, _ => newWord, options);
        }

        //  Display 

        private static void ShowCharacterFrequencies(int[] frequencies)
        {
            Console.WriteLine("Character frequencies:");
            for (int i = 0; i < frequencies.Length; i++)
            {
                if (frequencies[i] > 0)
                    Console.WriteLine($"'{(char)i}': {frequencies[i]}");
            }
        }

        private static void RunCaseFeatures(string input)
        {
            Console.WriteLine($"First letters: {string.Join(" ", GetFirstLetterOfEachWord(input).ToCharArray())}");

            var mode = GetEnum<TextConversionMode>("Select conversion mode");
            Console.WriteLine($"Converted: {ChangeCase(input, mode)}");

            var filter = GetEnum<LetterCaseFilter>("Select letter filter");
            Console.WriteLine($"{filter} count: {CountLetters(input, filter)}");
        }

        private static void RunCharacterFeatures(string input)
        {
            int[] frequencies = GetCharacterFrequencies(input);

            char target = GetCharacter("Enter a character to count:");
            Console.WriteLine($"Frequency of '{target}': {frequencies[target]}");
            ShowCharacterFrequencies(frequencies);

            char candidate = GetCharacter("Enter a character to check for a vowel:");
            Console.WriteLine($"'{candidate}' is {(IsVowel(candidate) ? "" : "not ")}a vowel.");

            char[] vowels = GetDistinctVowels(input);
            Console.WriteLine(vowels.Length > 0
                ? $"Vowels found: {string.Join(" ", vowels)}"
                : "No vowels found.");
        }

        private static void RunWordFeatures(string input)
        {
            string[] words = GetWords(input);
            Console.WriteLine($"Words ({words.Length}):");
            Console.WriteLine(string.Join(Environment.NewLine, words));
            Console.WriteLine($"Reversed word order: {ReverseWordOrder(input)}");

            var trimMode = GetEnum<TrimMode>("Select trim mode");
            Console.WriteLine($"Trimmed: [{Trim(input, trimMode)}]");

            string oldWord = GetText("Enter the word to replace:").Trim();
            string newWord = GetText("Enter the new word:").Trim();
            string replaced = ReplaceWord(input, oldWord, newWord);
            Console.WriteLine(replaced == input ? "Nothing changed." : $"Result: {replaced}");

            Console.WriteLine($"Joined: {JoinWords(new[] { "Ahmed", "Mohamed", "Ali" }, ", ")}");
        }

        private static void Main()
        {
            try
            {
                string input = GetText("Enter an ASCII string:");
                RunCaseFeatures(input);
                RunCharacterFeatures(input);
                RunWordFeatures(input);
            }
            catch (EndOfStreamException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}