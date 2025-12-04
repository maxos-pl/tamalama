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
    public partial class DinoGameWindow : Window
    {
        private int score = 0;
        private Action<int> onGameEnd;
        private DispatcherTimer gameTimer;
        private DispatcherTimer timeTimer;
        private Shape dino;
        private Rectangle ground;
        private List<Rectangle> obstacles = new List<Rectangle>();
        private bool jumping = false;
        private int jumpSpeed = 0;
        private int obstacleSpeed = 4; // чуть медленнее для более комфортной игры
        private Random rand = new Random();
        private int remainingTime = 30;
        private bool _gameActive = false; // флаг, игра началась

        private const double DinoWidth = 30;
        private const double DinoHeight = 20;

        public DinoGameWindow(Action<int> gameEndCallback)
        {
            InitializeComponent();
            onGameEnd = gameEndCallback;
            score = 0;
            ScoreText.Text = $"Очки: {score}";
            SetupGame();
            gameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) }; // Чуть медленнее для лучшего контроля
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
            timeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timeTimer.Tick += TimeTimer_Tick;
            timeTimer.Start();
            UpdateTimeDisplay(30);
            GameCanvas.Focus();
            _gameActive = true;
        }

        private void SetupGame()
        {
            // Dino - Ellipse for friendlier look
            dino = new Ellipse { Width = DinoWidth, Height = DinoHeight, Fill = Brushes.ForestGreen }; // nicer color
            Canvas.SetLeft(dino, 50);
            Canvas.SetTop(dino, 120);
            GameCanvas.Children.Add(dino);

            // Ground with gradient
            ground = new Rectangle { Width = 620, Height = 24, Fill = new LinearGradientBrush(Colors.SaddleBrown, Colors.BurlyWood, 90) };
            Canvas.SetTop(ground, 156);
            Canvas.SetLeft(ground, -20);
            GameCanvas.Children.Add(ground);

            // Initial obstacles
            CreateObstacleAt(350);
            CreateObstacleAt(550);
            CreateObstacleAt(800);
        }

        private void CreateObstacleAt(double position)
        {
            var obs = new Rectangle { Width = 18, Height = 28, Fill = Brushes.DarkOliveGreen, RadiusX = 4, RadiusY = 4 };
            Canvas.SetLeft(obs, position);
            Canvas.SetTop(obs, 128); // чуть ниже
            obstacles.Add(obs);
            GameCanvas.Children.Add(obs);
        }

        private void CreateObstacle()
        {
            double lastPos = 600;
            if (obstacles.Count > 0)
            {
                lastPos = Canvas.GetLeft(obstacles[obstacles.Count - 1]) + 260 + rand.Next(-30, 60);
            }
            lastPos = Math.Max(600, lastPos); // Минимум за экраном
            CreateObstacleAt(lastPos);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Dino jump - плавнее
            if (jumping)
            {
                double newTop = Canvas.GetTop(dino) - jumpSpeed;
                Canvas.SetTop(dino, newTop);
                jumpSpeed -= 1; // Меньшая гравитация для более плавного спуска
                if (Canvas.GetTop(dino) >= 120)
                {
                    Canvas.SetTop(dino, 120);
                    jumping = false;
                    jumpSpeed = 0;
                }
            }

            // Move and check obstacles
            List<Rectangle> toRemove = new List<Rectangle>();
            foreach (var obs in obstacles)
            {
                Canvas.SetLeft(obs, Canvas.GetLeft(obs) - obstacleSpeed);
                if (Canvas.GetLeft(obs) < -40)
                {
                    toRemove.Add(obs);
                    continue; // Пропускаем проверку коллизии для удаляемых
                }

                // Collision - улучшенная проверка: используем реальные размеры
                double dinoLeft = Canvas.GetLeft(dino);
                double dinoRight = dinoLeft + dino.Width;
                double obsLeft = Canvas.GetLeft(obs);
                double obsRight = obsLeft + obs.Width;
                double dinoTop = Canvas.GetTop(dino);
                double dinoBottom = dinoTop + dino.Height;
                double obsTop = Canvas.GetTop(obs);
                double obsBottom = obsTop + obs.Height;

                bool xOverlap = dinoLeft < obsRight && dinoRight > obsLeft;
                bool yOverlap = dinoTop < obsBottom && dinoBottom > obsTop;

                if (xOverlap && yOverlap)
                {
                    // Дополнительная проверка: если динозаврик выше препятствия (перепрыгнул), игнорируем
                    if (dinoBottom <= obsTop + 2)
                    {
                        // Перепрыгнул - зачёт
                    }
                    else
                    {
                        EndGame();
                        return;
                    }
                }
            }

            foreach (var obs in toRemove)
            {
                GameCanvas.Children.Remove(obs);
                obstacles.Remove(obs);
                score += 10;
                ScoreText.Text = $"Очки: {score}";
            }

            if (toRemove.Count > 0)
            {
                CreateObstacle();
            }

            // Increase speed over time/score
            if (score > 30) obstacleSpeed = 5;
            if (score > 70) obstacleSpeed = 7;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && Canvas.GetTop(dino) >= 120)
            {
                jumping = true;
                jumpSpeed = 12; // корректируем высоту прыжка
            }
            if (e.Key == Key.Escape)
            {
                // Treat Escape as cancel: stop timers and close without calling callback
                gameTimer?.Stop();
                timeTimer?.Stop();
                _gameActive = false;
                this.Close();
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
            if (!_gameActive) return; // если игра уже отменена, ничего не делаем
            gameTimer?.Stop();
            timeTimer?.Stop();
            _gameActive = false;
            int earnedMoney = score / 5;
            onGameEnd?.Invoke(earnedMoney);
            MessageBox.Show($"Игра окончена! Заработано: ${earnedMoney}");
            this.Close();
        }
    }
}