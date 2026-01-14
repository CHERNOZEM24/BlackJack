using BlackjackGame.Models;
using System.Collections.ObjectModel;

namespace BlackJackGame.Models
{
    public class Dealer
    {
        public ObservableCollection<Card> Hand { get; private set; }
        public int Score { get; private set; }
        public bool IsHiddenCard { get; set; }

        public Dealer()
        {
            Hand = new ObservableCollection<Card>();
            Score = 0;
            IsHiddenCard = true;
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
            IsHiddenCard = true;
        }

        private void CalculateScore()
        {
            if (IsHiddenCard && Hand.Count > 0)
            {
                Score = Hand[0].GetValue();
            }
            else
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

        public void RevealCard()
        {
            IsHiddenCard = false;
            CalculateScore();
        }
    }
}