using BlackjackGame.Models;
using System.Collections.ObjectModel;

namespace BlackJackGame.Models
{
    public class Player
    {
        public ObservableCollection<Card> Hand { get; private set; }
        public int Score { get; private set; }
        public int Balance { get; set; }
        public int Bet { get; set; }

        public Player()
        {
            Hand = new ObservableCollection<Card>();
            Balance = 1000;
            Score = 0;
        }

        public void AddCard(Card card)
        {
            Hand.Add(card);
            CalculateScore();
        }

        public void ClearHand()
        {
            Hand.Clear();
            Score = 0;
        }

        private void CalculateScore()
        {
            int score = 0;
            int aces = 0;

            foreach (var card in Hand)
            {
                if (card.Rank == Rank.Ace)
                {
                    aces++;
                    score += 11;
                }
                else
                {
                    score += card.GetValue();
                }
            }

            while (score > 21 && aces > 0)
            {
                score -= 10;
                aces--;
            }

            Score = score;
        }
    }
}