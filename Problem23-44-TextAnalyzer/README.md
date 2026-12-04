# Problem23-44-TextAnalyzer

A C# console application that analyzes and transforms ASCII text.

## Features

- Gets the first letter of each word
- Converts letter case
- Counts uppercase, lowercase or all letters
- Shows character frequencies
- Checks for vowels and lists the distinct vowels
- Lists words and reverses their order
- Trims whitespace
- Replaces whole words
- Joins a list of words

## Requirements

- .NET 8 SDK

## How to Run

This folder contains a standalone C# source file (`TextProcessor.cs`) without a `.csproj` project file.
To run the application:

1. Create a new C# console application outside this folder:

   ```bash
   dotnet new console -n TextAnalyzerApp
   ```

2. Replace the contents of `TextAnalyzerApp/Program.cs` with the contents of `TextProcessor.cs`.

3. Run the application:

   ```bash
   cd TextAnalyzerApp
   dotnet run
   ```

## Input Rules

- Only ASCII characters (codes 0-127) are accepted.
- Text cannot be empty or only whitespace. A single space is accepted when a character is requested.
- Menu options are entered by name and are not case-sensitive.