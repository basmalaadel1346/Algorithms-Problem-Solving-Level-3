# String Case Converter & Character Counter

A C# console application developed as part of the **Programming Advices** Problem-Solving track (Course 7, Problems 23–30). It provides interactive text transformation utilities and character frequency analysis with culture-invariant casing and strict input validation.

## Features

- **First-Letter Extraction:** Extracts and displays the first letter of every word in a given string while ignoring extra whitespace.
- **Flexible Text Case Conversion (`TextConversionMode`):**
  - `FirstLetterUppercase` / `FirstLetterLowercase`: Modifies the case of the first letter of each word while preserving the rest.
  - `Titlecase`: Capitalizes the first letter of each word and converts all remaining characters to lowercase.
  - `AllSentenceUppercase` / `AllSentenceLowercase`: Converts the entire string to uppercase or lowercase.
  - `InvertLetterCase`: Inverts the case of the first letter of every word.
  - `InvertSentenceCase`: Inverts the case of every character in the string.
- **Character Case Counting (`LetterCaseFilter`):** Counts total letters (`AllLetters`), uppercase letters (`Uppercase`), or lowercase letters (`Lowercase`).
- **Generic Input Validation:** Uses a reusable `GetEnumChoice<T>` helper to dynamically list valid enum options and re-prompt on invalid input without crashing.

## Key Concepts Applied

- **C# Generics & Reflection:** Generic enum parser (`GetEnumChoice<T>`) constrained to `struct` using `Enum.TryParse` and `Enum.IsDefined`.
- **Culture-Invariant Operations:** Uses `char.ToUpperInvariant` and `string.ToLowerInvariant` to guarantee consistent output regardless of system locale settings.
- **Efficient String Manipulation:** Leverages `StringBuilder` for character-by-character transformations and LINQ (`Select`) for full-sentence inversion.
- **Pattern Matching:** Uses `switch` expressions with `when` guards for clean character filtering.

## Sample Output

```text
Enter a string:
hello world from CSharp
First letters of each word:
h w f C
Enter the desired conversion mode (FirstLetterUppercase, FirstLetterLowercase, Titlecase, AllSentenceUppercase, AllSentenceLowercase, InvertLetterCase, InvertSentenceCase):
Titlecase
String after conversion:
Hello World From Csharp
Count of letters in the string: 20
Enter the desired letter case filter (Uppercase, Lowercase, AllLetters):
Uppercase
Count of characters in the specified case: 2