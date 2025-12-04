using System;
using System.Windows;

namespace tamagoci
{
    public partial class MiniGamesWindow : Window
    {
        private Action<int> onGameEnd;

        public MiniGamesWindow(Action<int> gameEndCallback)
        {
            InitializeComponent();
            onGameEnd = gameEndCallback;
        }

        private void PlantButton_Click(object sender, RoutedEventArgs e)
        {
            var plantGame = new PlantGameWindow(onGameEnd);
            plantGame.ShowDialog();
        }

        private void SnakeButton_Click(object sender, RoutedEventArgs e)
        {
            var snakeGame = new SnakeGameWindow(onGameEnd);
            snakeGame.ShowDialog();
        }

        private void DinoButton_Click(object sender, RoutedEventArgs e)
        {
            var dinoGame = new DinoGameWindow(onGameEnd);
            dinoGame.ShowDialog();
        }

        private void DevilEvilButton_Click(object sender, RoutedEventArgs e)
        {
            var devilEvilGame = new DevilEvilGameWindow(onGameEnd);
            devilEvilGame.ShowDialog();
        }
    }
}