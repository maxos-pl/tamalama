using System;
using System.Windows;
using System.Windows.Threading;

namespace tamagoci
{
    public partial class PlantGameWindow : Window
    {
        private int score = 0;
        private int growth = 0;
        private string[] stages = { "Семя", "Росток", "Растение", "Цветок" };
        private int currentStage = 0;
        private Action<int> onGameEnd;
        private DispatcherTimer gameTimer;
        private DispatcherTimer autoGrowthTimer;
        private bool _gameActive = false;

        public PlantGameWindow(Action<int> gameEndCallback)
        {
            InitializeComponent();
            onGameEnd = gameEndCallback;
            score = 0;
            growth = 0;
            currentStage = 0;
            UpdateDisplay();
            gameTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
            autoGrowthTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            autoGrowthTimer.Tick += AutoGrowth_Tick;
            autoGrowthTimer.Start();
            UpdateTimeDisplay(30);
            _gameActive = true;
            this.Closed += PlantGameWindow_Closed;
        }

        private void PlantGameWindow_Closed(object sender, EventArgs e)
        {
            // Ensure timers stopped and callback won't fire after window closed
            _gameActive = false;
            gameTimer?.Stop();
            autoGrowthTimer?.Stop();
        }

        private void WaterButton_Click(object sender, RoutedEventArgs e)
        {
            growth += 10;
            CheckStageProgress();
            UpdateDisplay();
        }

        private void LightButton_Click(object sender, RoutedEventArgs e)
        {
            growth += 5;
            CheckStageProgress();
            UpdateDisplay();
        }

        private void CheckStageProgress()
        {
            if (growth >= 100)
            {
                score += 10 * (currentStage + 1); // Больше очков за продвинутые стадии
                growth = 0;
                currentStage++;
                if (currentStage >= stages.Length)
                {
                    currentStage = stages.Length - 1;
                    growth = 100;
                }
            }
        }

        private void AutoGrowth_Tick(object sender, EventArgs e)
        {
            growth += 1; // Авто-рост
            if (growth >= 100)
            {
                CheckStageProgress();
            }
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            GrowthBar.Value = growth;
            ScoreText.Text = $"Очки: {score}";
            StageText.Text = $"Стадия: {stages[currentStage]}";
        }

        private int remainingTime = 30;
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!_gameActive) return;
            remainingTime--;
            UpdateTimeDisplay(remainingTime);
            if (remainingTime <= 0)
            {
                gameTimer.Stop();
                autoGrowthTimer.Stop();
                int earnedMoney = score / 5;
                onGameEnd?.Invoke(earnedMoney);
                MessageBox.Show($"Игра окончена! Заработано: ${earnedMoney}");
                _gameActive = false;
                this.Close();
            }
        }

        private void UpdateTimeDisplay(int seconds)
        {
            TimeText.Text = $"Время: {seconds} сек";
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                // cancel game without rewarding
                _gameActive = false;
                gameTimer?.Stop();
                autoGrowthTimer?.Stop();
                this.Close();
            }
        }
    }
}