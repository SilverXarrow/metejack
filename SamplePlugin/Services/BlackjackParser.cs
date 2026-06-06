// SamplePlugin/Services/BlackjackParser.cs
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SamplePlugin.Models;

namespace SamplePlugin.Services;

/// <summary>
/// Service responsible for parsing unstructured chat messages into structured card data.
/// This component must be robust to varying user phrasing.
/// </summary>
public static class BlackjackParser
{
    private static readonly Dictionary<string, Suit> _suitMap = new Dictionary<string, Suit>(StringComparer.OrdinalIgnoreCase)
    {
        {"clubs", Suit.Clubs},
        {"diamonds", Suit.Diamonds},
        {"hearts", Suit.Hearts},
        {"spades", Suit.Spades}
    };

    private static readonly Dictionary<string, int> _valueMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        {"ace", 1}, // Hand logic handles Ace as 1 or 11
        {"two", 2}, {"three", 3}, {"four", 4}, {"five", 5}, {"six", 6},
        {"seven", 7}, {"eight", 8}, {"nine", 9}, {"ten", 10}, {"jack", 10}, {"knight", 10},
        {"queen", 10}, {"king", 10}
    };

    /// <summary>
    /// Attempts to parse a raw chat message and extracts all visible card details.
    /// Returns an empty list if no cards are found or the format is unknown.
    /// </summary>
    /// <param name="rawMessage">The unstructured text from the party chat.</param>
    /// <returns>A list of parsed Card objects for the draw.</returns>
    public static List<Card> ParseChatForCards(string rawMessage)
    {
        var cards = new List<Card>();

        // Regex Strategy: Look for patterns that combine a number/rank and a suit.
        // This is complex, so we use multiple passes.

        // 1. Attempt to parse explicit "X of Y" format (e.g., "7 of spades")
        var patternOf = new Regex(@"(?i)((\d+|ace|knight|queen|king)\s+of\s+(spades|clubs|hearts|diamonds))", RegexOptions.Compiled);
        foreach (Match match in patternOf.Matches(rawMessage))
        {
            string cardString = match.Groups[0].Value().Trim();
            if (TryParseCardFromDescription(cardString, out var card))
            {
                cards.Add(card);
            }
        }

        // 2. Look for explicit Rank-Suit pairs that might be listed without "of"
        var patternRankSuit = new Regex(@"(?i)((\d+|ace|knight|queen|king)\s+(spades|clubs|hearts|diamonds))", RegexOptions.Compiled);
        foreach (Match match in patternRankSuit.Matches(rawMessage))
        {
            string cardString = match.Groups[0].Value().Trim();
            if (!cards.Any(c => IsSameCard(c, cardString))) // Prevent duplicates if multiple patterns hit the same card
            {
                if (TryParseCardFromDescription(cardString, out var card))
                {
                    cards.Add(card);
                }
            }
        }

        // Future enhancement: Handle simple numeric/text inputs like "A of H"
        // ...

        return cards;
    }

    /// <summary>
    /// Helper method to parse a single, descriptive card string into a Card object.
    /// </summary>
    private static bool TryParseCardFromDescription(string description, out Card result)
    {
        result = default!;
        var parts = Regex.Match(description, @"\s+of\s+(spades|clubs|hearts|diamonds)$", RegexOptions.IgnoreCase).Value;

        if (!_suitMap.TryGetValue(parts.ToLower(), out var suit)) return false;

        // Assuming the value is found earlier in the description (e.g., "7 of spades")
        var rankMatch = Regex.Match(description, @"\b(\w{1,2}(?:-\w){0,2})\s+of", RegexOptions.IgnoreCase);
        if (!rankMatch.Success) return false;

        string rankString = rankMatch.Groups[1].Value().ToLower();
        if (!_valueMap.TryGetValue(rankString, out var value)) return false;

        result = new Card(value, suit);
        return true;
    }

    // --- Utility Helpers (Placeholder) ---

    private static bool IsSameCard(Card c, string description)
    {
        // Placeholder: Logic needed to determine if card 'c' is already represented by the 'description'.
        // For simplicity in this step, we assume successful parsing means a unique card.
        return false;
    }
}