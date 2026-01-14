using BlackjackGame.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJackGame.Models
{
    public class Deck
    {
        private List<Card> _cards = new List<Card>();
        private Random _random = new Random();

        public Deck()
        {
            InitializeDeck();
        }

        private void InitializeDeck()
        {
            _cards.Clear();

            Suit[] allSuits = { Suit.Hearts, Suit.Diamonds, Suit.Clubs, Suit.Spades };

            Rank[] allRanks = {
                Rank.Two, Rank.Three, Rank.Four, Rank.Five, Rank.Six, Rank.Seven,
                Rank.Eight, Rank.Nine, Rank.Ten, Rank.Jack, Rank.Queen, Rank.King, Rank.Ace
            };

            foreach (var suit in allSuits)
            {
                foreach (var rank in allRanks)
                {
                    _cards.Add(new Card(suit, rank));
                }
            }

            Shuffle();
        }

        private void Shuffle()
        {
            _cards = _cards.OrderBy(c => _random.Next()).ToList();
        }

        public Card DrawCard()
        {
            if (_cards.Count == 0)
            {
                InitializeDeck();
            }

            Card card = _cards[0];
            _cards.RemoveAt(0);
            return card;
        }

        public int CardsRemaining => _cards.Count;
    }
}