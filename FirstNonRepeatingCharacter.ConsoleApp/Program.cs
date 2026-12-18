
using System;
using System.Collections.Generic;
using System.Linq;

// ============================================================
// CHALLENGE 5: FIRST NON-REPEATING CHARACTER
// ============================================================
//
// Objective:
// Return the first character that occurs exactly once.
//
// Requirements:
// - Case-insensitive comparison.
// - Handle null and empty strings.
// - Preserve original character casing.
// - Return null when no unique character exists.
//
// ============================================================
// SOLUTION 1: LINQ APPROACH (INTERMEDIATE)
// ============================================================

Console.WriteLine("========== SOLUTION 1: LINQ (INTERMEDIATE) ==========");

var input = "swiSS";

var firstUniqueCharacter = input
    .GroupBy(character => char.ToLowerInvariant(character))
    .Select(group => new
    {
        Character = group.Key,
        Frequency = group.Count()
    })
    .FirstOrDefault(group => group.Frequency == 1);

Console.WriteLine(
    firstUniqueCharacter is null
        ? "No unique characters found."
        : $"First non-repeating character: {firstUniqueCharacter.Character}");

// Intermediate-level explanation:
//
// 1. GroupBy() groups characters using normalized lowercase keys.
// 2. Select() projects each group into a character and its frequency.
// 3. FirstOrDefault() finds the first group with a frequency of one.
//
// Time Complexity: O(n) average.
// Space Complexity: O(n).
//
// Limitation:
// The implementation returns the normalized character rather than
// preserving its original casing. It also assumes input is not null.
//
// ============================================================
// SOLUTION 2: DICTIONARY APPROACH (SENIOR)
// ============================================================

Console.WriteLine();
Console.WriteLine("========== SOLUTION 2: DICTIONARY (SENIOR) ==========");

var testCases = new string?[]
{
    "swiss",
    "aabbc",
    "aabbcc",
    "abcdef",
    "aAbBcD",
    "",
    " ",
    "  a  ",
    "1122334",
    "AaBbCc",
    null
};

foreach (var testCase in testCases)
{
    var result = FindFirstNonRepeatingCharacter(testCase);

    Console.WriteLine(
        $"Input: {testCase ?? "<null>"}, " +
        $"Result: {result?.ToString() ?? "No unique character found"}");
}

// Senior-level implementation:
//
// Uses a Dictionary to count character frequencies.
//
// The algorithm performs two iterations:
// 1. Build a frequency map.
// 2. Find the first character whose frequency is exactly one.
//
// Time Complexity: O(n) average.
// Space Complexity: O(n).
//
// Why this approach?
// - Explicit control over the algorithm.
// - Efficient average-case dictionary lookups.
// - Preserves the original character's casing.
// - Preserves the original character order.
// - Handles null and empty input.
// - Returns immediately when a unique character is found.

static char? FindFirstNonRepeatingCharacter(string? input)
{
    // Handle null and empty input.
    if (string.IsNullOrEmpty(input))
    {
        return null;
    }

    var characterFrequencies = new Dictionary<char, int>();

    // FIRST PASS:
    // Count the frequency of each character.
    //
    // ToLowerInvariant() provides case-insensitive comparison.
    // TryGetValue() retrieves the existing frequency in one lookup.
    foreach (var character in input)
    {
        var normalizedCharacter = char.ToLowerInvariant(character);

        characterFrequencies.TryGetValue(
            normalizedCharacter,
            out var frequency);

        characterFrequencies[normalizedCharacter] = frequency + 1;
    }

    // SECOND PASS:
    // Traverse the original string to identify the first unique character.
    //
    // Using the original character preserves its original casing.
    // Dictionary lookups have O(1) average time complexity.
    foreach (var character in input)
    {
        var normalizedCharacter = char.ToLowerInvariant(character);

        if (characterFrequencies[normalizedCharacter] == 1)
        {
            return character;
        }
    }

    // No character occurs exactly once.
    return null;
}
