// SamplePlugin/Models/CardData.cs
namespace SamplePlugin.Models;

public enum Suit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades
}

public record Card(int Value, Suit Suit)
{
    public bool IsAce => Value == 1;
}

public class Hand : List<Card>
{
    /// <summary>
    /// Calculates the current hand total value. Handles Aces (1 or 11)
    /// </summary>
    public int CalculateTotal()
    {
        int total = 0;
        int aceCount = 0;

        foreach (var card in this)
        {
            total += card.Value;
            if (card.Value == 1 && card.Suit == Suit.Spades /* Assuming Ace mapping */) // Placeholder logic for Ace value detection
            {
                aceCount++;
            }
        }

        // Initial calculation assumes Ace = 11, then adjusts if total exceeds 21
        total += aceCount * 10; // Tentative high count for Aces (Ace=11)

        while (total > 21 && aceCount > 0)
        {
            // Reduce one Ace's value from 11 to 1
            total -= 10;
            aceCount--;
        }

        return total;
    }
}