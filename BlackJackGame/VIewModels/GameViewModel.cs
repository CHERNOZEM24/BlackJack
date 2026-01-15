using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BlackJackGame.Models;

namespace BlackJackGame.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Deck _deck;
        private Player _player;
        private Dealer _dealer;
        private bool _gameInProgress;
        private string _message;

        public Player Player => _player;
        public Dealer Dealer => _dealer;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public ICommand HitCommand { get; }
        public ICommand StandCommand { get; }
        public ICommand DealCommand { get; }

        public GameViewModel()
        {
            _deck = new Deck();
            _player = new Player();
            _dealer = new Dealer();
            _message = "Нажмите 'Раздать' для начала игры";

            HitCommand = new RelayCommand(Hit, () => _gameInProgress);
            StandCommand = new RelayCommand(Stand, () => _gameInProgress);
            DealCommand = new RelayCommand(Deal, () => !_gameInProgress);
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Deal()
        {
            _player.ClearHand();
            _dealer.ClearHand();

            _player.AddCard(_deck.DrawCard());
            _dealer.AddCard(_deck.DrawCard());
            _player.AddCard(_deck.DrawCard());
            _dealer.AddCard(_deck.DrawCard());

            _gameInProgress = true;
            Message = $"Ваш счет: {_player.Score}. Взять еще или остановиться?";
        }

        private void Hit()
        {
            _player.AddCard(_deck.DrawCard());

            if (_player.Score > 21)
            {
                _gameInProgress = false;
                Message = $"Перебор! {_player.Score} очков. Вы проиграли.";
            }
            else
            {
                Message = $"Ваш счет: {_player.Score}. Взять еще или остановиться?";
            }
        }

        private void Stand()
        {
            _dealer.RevealCard();

            while (_dealer.Score < 17)
            {
                _dealer.AddCard(_deck.DrawCard());
            }

            _gameInProgress = false;
            Message = DetermineWinner();
        }

        private string DetermineWinner()
        {
            if (_dealer.Score > 21)
                return $"Дилер перебрал ({_dealer.Score})! Вы выиграли!";

            if (_player.Score > _dealer.Score)
                return $"Вы выиграли! {_player.Score} против {_dealer.Score}";

            if (_player.Score == _dealer.Score)
                return $"Ничья! {_player.Score} против {_dealer.Score}";

            return $"Вы проиграли! {_player.Score} против {_dealer.Score}";
        }
    }
}