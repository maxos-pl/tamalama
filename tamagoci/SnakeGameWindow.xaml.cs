using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace tamagoci
{
    public partial class SnakeGameWindow : Window
    {
        private int score = 0;
        private Action<int> onGameEnd;
        private DispatcherTimer gameTimer;
        private DispatcherTimer timeTimer;
        private List<Ellipse> snakeBody = new List<Ellipse>();
        private Ellipse food;
        private int directionX = 10;
        private int directionY = 0;
        private double snakeX = 190;
        private double snakeY = 170;
        private int speed = 200; // ms interval, lower = faster
        private Random rand = new Random();
        private int remainingTime = 30;

        public SnakeGameWindow(Action<int> gameEndCallback)
        {
            InitializeComponent();
            onGameEnd = gameEndCallback;
            score = 0;
            ScoreText.Text = $"Очки: {score}";
            CreateSnake();
            CreateFood();
            gameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(speed) };
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
            timeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timeTimer.Tick += TimeTimer_Tick;
            timeTimer.Start();
            UpdateTimeDisplay(30);
            GameCanvas.Focus();
        }

        private void CreateSnake()
        {
            // Fixed length 3
            for (int i = 0; i < 3; i++)
            {
                Ellipse part = new Ellipse { Width = 10, Height = 10, Fill = Brushes.Green };
                Canvas.SetLeft(part, snakeX - i * 10);
                Canvas.SetTop(part, snakeY);
                snakeBody.Add(part);
                GameCanvas.Children.Add(part);
            }
        }

        private void CreateFood()
        {
            food = new Ellipse { Width = 10, Height = 10, Fill = Brushes.Red };
            Canvas.SetLeft(food, rand.Next(0, 370));
            Canvas.SetTop(food, rand.Next(0, 330));
            GameCanvas.Children.Add(food);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Move snake
            for (int i = snakeBody.Count - 1; i > 0; i--)
            {
                Canvas.SetLeft(snakeBody[i], Canvas.GetLeft(snakeBody[i - 1]));
                Canvas.SetTop(snakeBody[i], Canvas.GetTop(snakeBody[i - 1]));
            }
            snakeX += directionX;
            snakeY += directionY;
            Canvas.SetLeft(snakeBody[0], snakeX);
            Canvas.SetTop(snakeBody[0], snakeY);

            // Wall collision - simple wrap around
            if (snakeX < 0) snakeX = 370;
            if (snakeX > 370) snakeX = 0;
            if (snakeY < 0) snakeY = 330;
            if (snakeY > 330) snakeY = 0;

            // Self collision - game over if hit body
            for (int i = 1; i < snakeBody.Count; i++)
            {
                if (Math.Abs(Canvas.GetLeft(snakeBody[0]) - Canvas.GetLeft(snakeBody[i])) < 10 &&
                    Math.Abs(Canvas.GetTop(snakeBody[0]) - Canvas.GetTop(snakeBody[i])) < 10)
                {
                    EndGame();
                    return;
                }
            }

            // Eat food
            if (Math.Abs(snakeX - Canvas.GetLeft(food)) < 10 && Math.Abs(snakeY - Canvas.GetTop(food)) < 10)
            {
                score += 10;
                ScoreText.Text = $"Очки: {score}";
                GameCanvas.Children.Remove(food);
                CreateFood();
                speed = Math.Max(50, speed - 20); // Increase speed
                gameTimer.Interval = TimeSpan.FromMilliseconds(speed);
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Left:
                    if (directionX == 0) { directionX = -10; directionY = 0; }
                    break;
                case Key.Right:
                    if (directionX == 0) { directionX = 10; directionY = 0; }
                    break;
                case Key.Up:
                    if (directionY == 0) { directionX = 0; directionY = -10; }
                    break;
                case Key.Down:
                    if (directionY == 0) { directionX = 0; directionY = 10; }
                    break;
                case Key.Escape:
                    EndGame();
                    break;
            }
        }

        private void TimeTimer_Tick(object sender, EventArgs e)
        {
            remainingTime--;
            UpdateTimeDisplay(remainingTime);
            if (remainingTime <= 0)
            {
                EndGame();
            }
        }

        private void UpdateTimeDisplay(int seconds)
        {
            TimeText.Text = $"Время: {seconds} сек";
        }

        private void EndGame()
        {
            gameTimer.Stop();
            timeTimer.Stop();
            int earnedMoney = score / 5;
            onGameEnd(earnedMoney);
            MessageBox.Show($"Игра окончена! Заработано: ${earnedMoney}");
            this.Close();
        }
    }
}