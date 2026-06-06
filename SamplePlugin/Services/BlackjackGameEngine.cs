// SamplePlugin/Services/BlackjackGameEngine.cs
using System;
using System.Collections.Generic;
using System.Linq;
using SamplePlugin.Models;
 // Assume a utility namespace for PlayerId or similar identifiers

namespace SamplePlugin.Services;

/// <summary>
/// The core game logic engine that manages player hands, processes card inputs,
/// and evaluates the Blackjack state according to standard rules.
/// </summary>
public class BlackjackGameEngine
{
    // Tracks the current hand for each participant in a round.
    private readonly Dictionary<PlayerId, Hand> _playerHands = new Dictionary<PlayerId, Hand>();

    // The ID of the player whose UI needs to display the analysis (The Author).
    public PlayerId AuthorId { get; private set; }

    public BlackjackGameEngine(PlayerId authorId)
    {
        AuthorId = authorId;
        // Initialize game state. For now, only track hands when a round starts.
    }

    /// <summary>
    /// Starts a new hand for all participants or resets the engine for a fresh round.
    /// </summary>
    public void StartNewRound(IEnumerable<PlayerId> activePlayers)
    {
        _playerHands.Clear();
        foreach (var player in activePlayers)
        {
            _playerHands[player] = new Hand();
        }

        // Give the author's hand a starting point or empty it.
        Console.WriteLine($"Blackjack Engine: New round started for {activePlayers.Count()} players.");
    }

    /// <summary>
    /// Processes incoming card input from a player, adding it to their active hand.
    /// </summary>
    /// <param name="playerId">The ID of the player making the draw.</param>
    /// <param name="card">The successfully parsed Card object.</param>
    /// <returns>A description of the action or error message.</returns>
    public string ProcessCardInput(PlayerId playerId, Card card)
    {
        if (!_playerHands.ContainsKey(playerId))
        {
            return $"Error: Player ID {playerId} not found in current round state.";
        }

        // 1. Add the card to the player's hand and update the hand total.
        var hand = _playerHands[playerId];
        hand.Add(card);
        int totalBefore = CalculateHandTotalSnapshot(hand);

        // Since the Hand model recalculates based on its internal structure,
        // we just need to ensure it's updated for the next read.
        string message = $"Player {playerId} drew card: {GetCardDescription(card)}.";

        if (totalBefore > 21)
        {
            return $"{message} WARNING: Player hand exceeded 21 points!";
        }

        // Further validation logic goes here (e.g., checking if the dealer is supposed to play next).
        return message;
    }


    /// <summary>
    /// Core rule evaluation for BlackJack rules (Natural Blackjack, Bust, Dealer Hit/Stand).
    /// </summary>
    /// <param name="sourceId">The ID of the player making the move (optional).</param>
    /// <returns>A comprehensive status string describing game state changes.</returns>
    public string EvaluateGameTurn(PlayerId sourceId = default)
    {
        // 1. Check for immediate bust condition on *any* hand.
        foreach (var kvp in _playerHands.Where(h => h.Key != sourceId)) // Don't evaluate the player who just acted yet? Depends on flow design.
        {
            int total = kvp.Value.CalculateTotal();
            if (total > 21)
            {
                return $"Player {kvp.Key} BUSTED! Total: {total}. Hand reset.";
            }
        }

        // 2. Check for Natural Blackjack (First two cards).
        foreach (var kvp in _playerHands)
        {
            if (kvp.Value.Count == 2 && IsNaturalBlackjack(kvp.Value))
            {
                return $"Player {kvp.Key} has a natural BLACKJACK! Total: {kvp.Value.CalculateTotal()}.";
            }
        }

        // 3. Dealer logic (Requires determining if the dealer's turn starts).
        // This is placeholder for complex AI/logic execution based on game flow state.
        if (_playerHands.Values.Any(h => h.Count > 0))
        {
            return "Game State: A round is active and hands are being tracked.";
        }

        return "Game State: Waiting for the first draw or new hand start.";
    }


    // --- Private Helper Methods ---

    private bool IsNaturalBlackjack(Hand hand)
    {
        if (hand.Count != 2) return false;
        int total = hand.CalculateTotal();
        return total == 21;
    }

    private int CalculateHandTotalSnapshot(Hand hand)
    {
        // Helper for logging state changes before the new card is added/processed.
        if (hand.Count == 0) return 0;
        return hand.CalculateTotal();
    }

    private string GetCardDescription(Card card)
    {
        string rankStr = card.IsAce ? "Ace" : $"{card.Value}";
        // Placeholder: Need a mapping from Suit enum to readable name for the message.
        var suitName = card.Suit switch
        {
            Suit.Clubs => "Clubs",
            Suit.Diamonds => "Diamonds",
            Suit.Hearts => "Hearts",
            Suit.Spades => "Spades",
            _ => "Unknown"
        };
        return $"{rankStr} of {suitName}";
    }
}