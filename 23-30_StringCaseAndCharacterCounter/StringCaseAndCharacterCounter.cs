using System;
using System.Linq;
using System.Text;

namespace prob23
{
    internal class Program
    {
        public enum TextConversionMode
        {
            FirstLetterUppercase,
            FirstLetterLowercase,
            Titlecase,
            AllSentenceUppercase,
            AllSentenceLowercase,
            InvertLetterCase,
            InvertSentenceCase
        }

        public enum LetterCaseFilter
        {
            Uppercase,
            Lowercase,
            AllLetters
        }

        public static string GetString(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Input cannot be empty.");
            }
        }

        public static T GetEnumChoice<T>(string prompt) where T : struct
        {
            string validOptions = string.Join(", ", Enum.GetNames(typeof(T)));

            while (true)
            {
                Console.WriteLine($"{prompt} ({validOptions}):");
                string input = Console.ReadLine()?.Trim();

                if (Enum.TryParse(input, true, out T result) && Enum.IsDefined(typeof(T), result))
                    return result;

                Console.WriteLine($"Invalid option. Valid options: {validOptions}");
            }
        }

        public static string GetFirstLetterOfEachWord(string input)
        {
            StringBuilder sb = new StringBuilder();
            bool isFirstLetter = true;

            foreach (char c in input)
            {
                if (char.IsWhiteSpace(c))
                {
                    isFirstLetter = true;
                }
                else
                {
                    if (isFirstLetter)
                        sb.Append(c);

                    isFirstLetter = false;
                }
            }

            return sb.ToString();
        }

        public static char ConvertFirstLetter(char letter, TextConversionMode mode)
        {
            switch (mode)
            {
                case TextConversionMode.FirstLetterUppercase:
                case TextConversionMode.Titlecase:
                    return char.ToUpperInvariant(letter);
                case TextConversionMode.FirstLetterLowercase:
                    return char.ToLowerInvariant(letter);
                case TextConversionMode.InvertLetterCase:
                    return InvertCase(letter);
                default:
                    throw new ArgumentException("Invalid mode for a single letter.");
            }
        }

        public static char InvertCase(char c)
        {
            return char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c);
        }

        public static string ChangeCaseType(string input, TextConversionMode mode)
        {
            switch (mode)
            {
                case TextConversionMode.AllSentenceUppercase:
                    return input.ToUpperInvariant();
                case TextConversionMode.AllSentenceLowercase:
                    return input.ToLowerInvariant();
                case TextConversionMode.InvertSentenceCase:
                    return new string(input.Select(InvertCase).ToArray());
            }

            StringBuilder sb = new StringBuilder();
            bool isFirstLetter = true;

            foreach (char c in input)
            {
                if (char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                    isFirstLetter = true;
                }
                else
                {
                    if (isFirstLetter)
                        sb.Append(ConvertFirstLetter(c, mode));
                    else
                        sb.Append(mode == TextConversionMode.Titlecase ? char.ToLowerInvariant(c) : c);

                    isFirstLetter = false;
                }
            }

            return sb.ToString();
        }

        public static int CountCharactersOfType(string input, LetterCaseFilter filter)
        {
            int count = 0;

            foreach (char c in input)
            {
                switch (filter)
                {
                    case LetterCaseFilter.Uppercase when char.IsUpper(c):
                    case LetterCaseFilter.Lowercase when char.IsLower(c):
                    case LetterCaseFilter.AllLetters when char.IsLetter(c):
                        count++;
                        break;
                }
            }

            return count;
        }

        static void Main(string[] args)
        {
            string input = GetString("Enter a string:");

            Console.WriteLine("First letters of each word:");
            Console.WriteLine(string.Join(" ", GetFirstLetterOfEachWord(input).ToCharArray()));

            TextConversionMode mode = GetEnumChoice<TextConversionMode>("Enter the desired conversion mode");
            Console.WriteLine($"String after conversion:\n{ChangeCaseType(input, mode)}");

            Console.WriteLine($"Count of letters in the string: {CountCharactersOfType(input, LetterCaseFilter.AllLetters)}");

            LetterCaseFilter filter = GetEnumChoice<LetterCaseFilter>("Enter the desired letter case filter");
            Console.WriteLine($"Count of characters in the specified case: {CountCharactersOfType(input, filter)}");

            Console.ReadLine();
        }
    }
}