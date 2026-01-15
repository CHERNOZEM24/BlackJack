using BlackjackGame.Models;
using BlackJackGame.Models;
using System.Windows;
using System.Windows.Controls;

namespace BlackJackGame.Views
{
    public partial class MainWindow : Window
    {
        private Deck _deck;
        private Player _player;
        private Dealer _dealer;
        private bool _gameInProgress;

        public MainWindow()
        {
            InitializeComponent();

            _deck = new Deck();
            _player = new Player();
            _dealer = new Dealer();

            UpdateUI();
        }

        private void UpdateUI()
        {
            PlayerScoreText.Text = _player.Score.ToString();
            DealerScoreText.Text = _dealer.Score.ToString();

            PlayerCardsPanel.Children.Clear();
            foreach (var card in _player.Hand)
            {
                PlayerCardsPanel.Children.Add(CreateCardView(card));
            }

            DealerCardsPanel.Children.Clear();
            foreach (var card in _dealer.Hand)
            {
                DealerCardsPanel.Children.Add(CreateCardView(card));
            }

            HitButton.IsEnabled = _gameInProgress;
            StandButton.IsEnabled = _gameInProgress;
            DealButton.IsEnabled = !_gameInProgress;
        }

        private Border CreateCardView(Card card)
        {
            return new Border
            {
                Width = 70,
                Height = 100,
                Background = System.Windows.Media.Brushes.White,
                CornerRadius = new CornerRadius(5),
                Margin = new Thickness(5),
                Child = new TextBlock
                {
                    Text = $"{card.Rank}\n{card.Suit}",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center
                }
            };
        }

        private void DealButton_Click(object sender, RoutedEventArgs e)
        {
            _player.ClearHand();
            _dealer.ClearHand();

            _player.AddCard(_deck.DrawCard());
            _dealer.AddCard(_deck.DrawCard());
            _player.AddCard(_deck.DrawCard());
            _dealer.AddCard(_deck.DrawCard());

            _gameInProgress = true;
            MessageText.Text = $"Ваш счет: {_player.Score}. Взять еще?";

            UpdateUI();
        }

        private void HitButton_Click(object sender, RoutedEventArgs e)
        {
            _player.AddCard(_deck.DrawCard());

            if (_player.Score > 21)
            {
                _gameInProgress = false;
                MessageText.Text = $"Перебор! {_player.Score} очков. Вы проиграли.";
            }
            else
            {
                MessageText.Text = $"Ваш счет: {_player.Score}. Взять еще?";
            }

            UpdateUI();
        }

        private void StandButton_Click(object sender, RoutedEventArgs e)
        {
            _dealer.RevealCard();

            while (_dealer.Score < 17)
            {
                _dealer.AddCard(_deck.DrawCard());
            }

            _gameInProgress = false;

            if (_dealer.Score > 21)
                MessageText.Text = $"Дилер перебрал ({_dealer.Score})! Вы выиграли!";
            else if (_player.Score > _dealer.Score)
                MessageText.Text = $"Вы выиграли! {_player.Score} против {_dealer.Score}";
            else if (_player.Score == _dealer.Score)
                MessageText.Text = $"Ничья! {_player.Score} против {_dealer.Score}";
            else
                MessageText.Text = $"Вы проиграли! {_player.Score} против {_dealer.Score}";

            UpdateUI();
        }
    }
}