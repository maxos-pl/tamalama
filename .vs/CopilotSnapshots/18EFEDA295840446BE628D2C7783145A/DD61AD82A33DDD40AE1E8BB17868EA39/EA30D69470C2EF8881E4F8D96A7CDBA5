using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace tamagoci
{
    public partial class DevilEvilGameWindow : Window
    {
        private Action<int> onGameEnd;
        private DispatcherTimer gameTimer;
        private double playerX = 50;
        private double playerY = 320; // ИСПРАВЛЕНО: было 330, теперь 320 (выше стартовой платформы)
        private double velocityX = 0;
        private double velocityY = 0;
        private bool isJumping = false;
        private bool wasJumping = false;
        private bool movingLeft = false;
        private bool movingRight = false;
        private Rect playerRect;
        private List<Rect> platforms = new List<Rect>();
        private List<Rect> spikes = new List<Rect>();
        private List<Rect> weirdBlocks = new List<Rect>();
        private Rect goalRect;
        private Rect portalRect;
        private int currentLevel = 0;
        private DateTime startTime;
        private List<LevelData> levels;
        private double gravity = 0.5;
        private bool gravityFlipped = false;
        private double rotationAngle = 0;
        private bool controlsInverted = false;
        private WeirdMode currentWeirdMode = WeirdMode.None;
        private bool justRespawned = true;
        private bool darkTheme = true;
        private TextBox inputBox;
        private TextBlock problemText;
        private string currentProblem;
        private int correctAnswer;
        private Random rand = new Random();

        public enum WeirdMode
        {
            None,
            InvertControls,
            RotateScreen,
            WeirdBlocks,
            GravityFlip,
            TeleportChaos,
            ThemeToggle,
            MathPortal,
            MirrorWorld,
            ChaoticGravity
        }

        public class LevelData
        {
            public List<Rect> Platforms { get; set; } = new List<Rect>();
            public List<Rect> Spikes { get; set; } = new List<Rect>();
            public List<Rect> WeirdBlocks { get; set; } = new List<Rect>();
            public Rect Goal { get; set; }
            public string Description { get; set; }
            public WeirdMode Mode { get; set; }
            public string Hint { get; set; }
        }

        public DevilEvilGameWindow(Action<int> gameEndCallback)
        {
            InitializeComponent();
            this.Height = 600;
            this.Width = 600;
            GameCanvas.Height = 600;
            GameCanvas.Width = 600;
            onGameEnd = gameEndCallback;
            startTime = DateTime.Now;
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(16);
            gameTimer.Tick += GameTimer_Tick;

            // Add input elements
            inputBox = new TextBox { Name = "InputBox", Width = 100, Height = 25, Visibility = Visibility.Collapsed };
            Canvas.SetLeft(inputBox, 10);
            Canvas.SetTop(inputBox, 50);
            problemText = new TextBlock { Name = "ProblemText", Foreground = Brushes.White, FontSize = 14, Visibility = Visibility.Collapsed };
            Canvas.SetLeft(problemText, 10);
            Canvas.SetTop(problemText, 80);
            GameCanvas.Children.Add(inputBox);
            GameCanvas.Children.Add(problemText);
            inputBox.KeyDown += InputBox_KeyDown;

            levels = new List<LevelData>();
            levels.Add(new LevelData
            {
                Description = "Простой уровень для теста!",
                Platforms = new List<Rect> { new Rect(0, 350, 200, 50), new Rect(250, 250, 150, 20), new Rect(450, 150, 150, 20) },
                Spikes = new List<Rect> { new Rect(150, 330, 50, 20), new Rect(350, 230, 50, 20) },
                Goal = new Rect(550, 130, 30, 30),
                Mode = WeirdMode.None,
                Hint = "Прыгай осторожно через шипы."
            });
            levels.Add(new LevelData
            {
                Description = "Управление перевёрнуто: привыкай заново!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50), new Rect(150, 200, 100, 20), new Rect(300, 150, 100, 20), new Rect(450, 250, 100, 20) },
                Spikes = new List<Rect> { new Rect(200, 330, 50, 20), new Rect(400, 330, 50, 20) },
                Goal = new Rect(550, 230, 30, 30),
                Mode = WeirdMode.InvertControls,
                Hint = "A = вправо, D = влево. Не паникуй!"
            });
            levels.Add(new LevelData
            {
                Description = "Экран повернётся: мир на боку!",
                Platforms = new List<Rect> { new Rect(0, 350, 150, 50), new Rect(200, 250, 100, 20), new Rect(350, 100, 100, 20) },
                Spikes = new List<Rect> { new Rect(100, 330, 50, 20), new Rect(300, 330, 50, 20) },
                Goal = new Rect(550, 80, 30, 30),
                Mode = WeirdMode.RotateScreen,
                Hint = "После первой платформы — поворот 90°. Коорды меняются: X<->Y."
            });
            levels.Add(new LevelData
            {
                Description = "Блоки: синие — исчезают, фиолетовые — прилипают!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50) },
                WeirdBlocks = new List<Rect>
                {
                    new Rect(100, 250, 80, 20), // Vanishing blue
                    new Rect(250, 200, 80, 20), // Sticky purple
                    new Rect(400, 150, 80, 20) // Vanishing blue
                },
                Spikes = new List<Rect> { new Rect(150, 330, 50, 20), new Rect(350, 330, 50, 20) },
                Goal = new Rect(550, 130, 30, 30),
                Mode = WeirdMode.WeirdBlocks,
                Hint = "Касни синий — он пропадёт. Фиолетовый — скользи по нему."
            });
            levels.Add(new LevelData
            {
                Description = "Телепорты: жёлтые блоки — прыжок в случайность!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50), new Rect(150, 200, 100, 20) },
                WeirdBlocks = new List<Rect>
                {
                    new Rect(100, 250, 50, 20), // Teleport to 300,200
                    new Rect(400, 250, 50, 20), // to 500,150
                    new Rect(500, 150, 50, 20) // to goal
                },
                Spikes = new List<Rect> { new Rect(200, 330, 100, 20), new Rect(450, 330, 50, 20) },
                Goal = new Rect(550, 130, 30, 30),
                Mode = WeirdMode.TeleportChaos,
                Hint = "Жёлтые блоки телепортируют вперёд. Используй их умно — не в шипы!"
            });
            // Level 6: Theme Toggle
            levels.Add(new LevelData
            {
                Description = "Прыжки меняют тему: тёмная/светлая!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50), new Rect(150, 250, 100, 20), new Rect(300, 200, 100, 20), new Rect(450, 150, 100, 20) },
                Spikes = new List<Rect> { new Rect(200, 330, 50, 20), new Rect(400, 330, 50, 20) },
                Goal = new Rect(550, 130, 30, 30),
                Mode = WeirdMode.ThemeToggle,
                Hint = "Каждый прыжок меняет тему. Дойди до цели!"
            });
            // Level 7: Math Portal
            levels.Add(new LevelData
            {
                Description = "Портал открывается ответом на задачу!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50), new Rect(150, 200, 100, 20), new Rect(300, 150, 100, 20) },
                Spikes = new List<Rect> { new Rect(200, 330, 50, 20) },
                Goal = new Rect(550, 130, 30, 30),
                Mode = WeirdMode.MathPortal,
                Hint = "Введи ответ на математическую задачу, чтобы открыть портал."
            });

            // New Level 8: Mirror World - left/right swapped visually
            levels.Add(new LevelData
            {
                Description = "Зеркальный мир: всё отзеркалено!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50), new Rect(100, 250, 120, 20), new Rect(320, 200, 120, 20) },
                Spikes = new List<Rect> { new Rect(250, 330, 50, 20) },
                Goal = new Rect(30, 130, 30, 30),
                Mode = WeirdMode.MirrorWorld,
                Hint = "Визуально зеркально — но управление обычное. Поиграй с восприятием!"
            });

            // New Level 9: Chaotic Gravity - gravity flips randomly
            levels.Add(new LevelData
            {
                Description = "Хаотичная гравитация: притяжение то вверх, то вниз!",
                Platforms = new List<Rect> { new Rect(0, 350, 600, 50), new Rect(150, 220, 100, 20), new Rect(350, 160, 100, 20) },
                Spikes = new List<Rect> { new Rect(200, 330, 50, 20), new Rect(420, 140, 50, 20) },
                Goal = new Rect(550, 130, 30, 30),
                Mode = WeirdMode.ChaoticGravity,
                Hint = "Гравитация меняется каждые несколько секунд. Не забывай адаптироваться!"
            });

            LoadLevel(0);
            gameTimer.Start();
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
            this.Closed += (s, e) => gameTimer.Stop();
        }

        private void LoadLevel(int levelIndex)
        {
            if (levelIndex >= levels.Count)
            {
                var totalTime = (DateTime.Now - startTime).TotalSeconds;
                var score = levels.Count * 25 + (int)(150 / Math.Max(1, totalTime));
                onGameEnd((int)score);
                this.Close();
                return;
            }
            if (gameTimer != null && gameTimer.IsEnabled)
            {
                gameTimer.Stop();
            }
            currentLevel = levelIndex;
            var level = levels[levelIndex];
            platforms.Clear();
            spikes.Clear();
            weirdBlocks.Clear();
            if (level.Platforms != null)
            {
                platforms.AddRange(level.Platforms);
            }
            if (level.Spikes != null)
            {
                spikes.AddRange(level.Spikes);
            }
            if (level.WeirdBlocks != null)
            {
                weirdBlocks.AddRange(level.WeirdBlocks);
            }
            goalRect = level.Goal;
            portalRect = Rect.Empty;
            currentWeirdMode = level.Mode;
            gravity = 0.5;
            gravityFlipped = false;
            controlsInverted = false;
            rotationAngle = 0;
            if (GameCanvas.RenderTransform != null)
            {
                GameCanvas.RenderTransform = null;
            }
            velocityX = 0;
            velocityY = 0;
            isJumping = false;
            wasJumping = false;
            justRespawned = true;
            darkTheme = true;
            UpdateTheme();
            // Clear only rectangles, keep text and input
            var rectanglesToRemove = GameCanvas.Children.OfType<Rectangle>().ToArray();
            foreach (var rect in rectanglesToRemove)
            {
                GameCanvas.Children.Remove(rect);
            }
            LevelText.Text = "Уровень " + (currentLevel + 1) + ": " + level.Description;
            HintText.Text = level.Hint;
            inputBox.Visibility = Visibility.Collapsed;
            problemText.Visibility = Visibility.Collapsed;
            if (currentWeirdMode == WeirdMode.MathPortal)
            {
                GenerateMathProblem();
                inputBox.Visibility = Visibility.Visible;
                problemText.Visibility = Visibility.Visible;
            }
            // ИСПРАВЛЕНО: Стартовая позиция изменена с 330 на 320
            playerX = 50;
            playerY = 320;
            playerRect = new Rect(playerX, playerY, 20, 20);
            // Дополнительная проверка для безопасного спавна
            bool safeSpawn = false;
            int attempts = 0;
            while (!safeSpawn && attempts < 10)
            {
                safeSpawn = true;
                foreach (var plat in platforms)
                {
                    if (playerRect.IntersectsWith(plat))
                    {
                        playerY = plat.Top - 25; // Поднимаем выше
                        playerRect = new Rect(playerX, playerY, 20, 20);
                        safeSpawn = false;
                        break;
                    }
                }
                attempts++;
            }
            DrawLevel();
            if (gameTimer != null && !gameTimer.IsEnabled)
            {
                gameTimer.Start();
            }
            // Более надежная установка флага justRespawned
            this.Dispatcher.BeginInvoke(new Action(() => {
                justRespawned = false;
            }), System.Windows.Threading.DispatcherPriority.Input);
        }

        private void UpdateTheme()
        {
            GameCanvas.Background = darkTheme ? Brushes.Black : Brushes.LightGray;
            LevelText.Foreground = darkTheme ? Brushes.White : Brushes.Black;
            HintText.Foreground = darkTheme ? Brushes.Yellow : Brushes.DarkBlue;
            problemText.Foreground = darkTheme ? Brushes.White : Brushes.Black;
            inputBox.Foreground = darkTheme ? Brushes.White : Brushes.Black;
            inputBox.Background = darkTheme ? Brushes.DarkGray : Brushes.White;
        }

        private void GenerateMathProblem()
        {
            int type = rand.Next(4);
            int a, b;
            switch (type)
            {
                case 0: // Addition
                    a = rand.Next(1, 11);
                    b = rand.Next(1, 11);
                    currentProblem = $"{a} + {b} = ?";
                    correctAnswer = a + b;
                    break;
                case 1: // Subtraction
                    a = rand.Next(2, 21);
                    b = rand.Next(1, a);
                    currentProblem = $"{a} - {b} = ?";
                    correctAnswer = a - b;
                    break;
                case 2: // Multiplication
                    a = rand.Next(1, 11);
                    b = rand.Next(1, 11);
                    currentProblem = $"{a} * {b} = ?";
                    correctAnswer = a * b;
                    break;
                default: // Division
                    a = rand.Next(1, 11);
                    b = rand.Next(1, a + 1);
                    currentProblem = $"{a * b} / {b} = ?";
                    correctAnswer = a;
                    break;
            }
            problemText.Text = currentProblem;
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (int.TryParse(inputBox.Text, out int answer) && answer == correctAnswer)
                {
                    portalRect = new Rect(500, 130, 50, 50);
                    inputBox.Visibility = Visibility.Collapsed;
                    problemText.Visibility = Visibility.Collapsed;
                    HintText.Text += "\n(Портал открыт! Дойди до цели.)";
                }
                else
                {
                    GenerateMathProblem();
                    inputBox.Text = "";
                }
            }
        }

        private void DrawLevel()
        {
            foreach (var plat in platforms)
            {
                AddRect(plat, Brushes.Green);
            }
            foreach (var spike in spikes)
            {
                AddRect(spike, Brushes.Red);
            }
            if (currentWeirdMode == WeirdMode.WeirdBlocks)
            {
                for (int i = 0; i < weirdBlocks.Count; i++)
                {
                    var block = weirdBlocks[i];
                    Brush blockColor;
                    if (i == 0 || i == 2)
                    {
                        blockColor = Brushes.Blue; // Vanishing
                    }
                    else if (i == 1)
                    {
                        blockColor = Brushes.Purple; // Sticky
                    }
                    else
                    {
                        blockColor = Brushes.Orange; // Default
                    }
                    AddRect(block, blockColor);
                }
            }
            else if (currentWeirdMode == WeirdMode.TeleportChaos)
            {
                foreach (var block in weirdBlocks)
                {
                    AddRect(block, Brushes.Yellow);
                }
            }
            else if (currentWeirdMode == WeirdMode.MirrorWorld)
            {
                // Mirror world visual: flip horizontally
                GameCanvas.RenderTransform = new ScaleTransform(-1, 1, 300, 300);
                foreach (var block in weirdBlocks)
                {
                    AddRect(block, Brushes.Orange);
                }
            }
            else
            {
                foreach (var block in weirdBlocks)
                {
                    AddRect(block, Brushes.Orange);
                }
            }
            AddRect(goalRect, Brushes.Yellow);
            if (!portalRect.IsEmpty)
            {
                AddRect(portalRect, Brushes.Magenta);
            }
            DrawPlayer();
        }

        private void AddRect(Rect rect, Brush brush)
        {
            var r = new Rectangle();
            r.Width = rect.Width;
            r.Height = rect.Height;
            r.Fill = brush;
            Canvas.SetLeft(r, rect.X);
            Canvas.SetTop(r, rect.Y);
            GameCanvas.Children.Add(r);
        }

        private void DrawPlayer()
        {
            Rectangle oldPlayer = null;
            foreach (var child in GameCanvas.Children.OfType<Rectangle>())
            {
                if (child.Fill is SolidColorBrush scb && scb.Color == Colors.Blue)
                {
                    oldPlayer = child;
                    break;
                }
            }
            if (oldPlayer != null)
            {
                GameCanvas.Children.Remove(oldPlayer);
            }
            var player = new Rectangle();
            player.Width = 20;
            player.Height = 20;
            player.Fill = Brushes.Blue;
            Canvas.SetLeft(player, playerX);
            Canvas.SetTop(player, playerY);
            GameCanvas.Children.Add(player);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Пропуск первого тика после респавна
            if (justRespawned) return;
            // Удаляем только Rectangle, оставляем TextBlock
            var rectangles = GameCanvas.Children.OfType<Rectangle>().ToArray();
            foreach (var rect in rectangles)
            {
                GameCanvas.Children.Remove(rect);
            }
            double speed = 6;
            if (movingLeft && movingRight)
            {
                velocityX = 0;
            }
            else if (movingLeft)
            {
                velocityX = controlsInverted ? speed : -speed;
            }
            else if (movingRight)
            {
                velocityX = controlsInverted ? -speed : speed;
            }
            else
            {
                velocityX *= 0.8; // Friction
            }
            playerX += velocityX;

            // Chaotic gravity: randomly flip every few seconds
            if (currentWeirdMode == WeirdMode.ChaoticGravity)
            {
                if (rand.NextDouble() < 0.01) // small chance each tick
                {
                    gravity = -gravity;
                    HintText.Text = "Гравитация изменилась!";
                }
            }

            velocityY += gravity;
            playerY += velocityY;
            // Проверка смерти ДО клиппинга
            if (playerY > 580 || playerY < -20)
            {
                LoadLevel(currentLevel);
                return;
            }
            playerRect = new Rect(playerX, playerY, 20, 20);
            playerX = Math.Max(0, Math.Min(580, playerX));
            playerY = Math.Max(0, Math.Min(580, playerY));
            bool onGround = false;
            foreach (var plat in platforms)
            {
                bool xOverlaps = playerX < plat.Right && playerX + 20 > plat.Left;
                bool landed = false;
                double yDiff = (playerY + 20) - plat.Top;
                bool almostTouching = xOverlaps && yDiff >= -1 && yDiff <= 8 && velocityY >= 0;
                if (almostTouching || playerRect.IntersectsWith(plat))
                {
                    playerY = plat.Top - 20;
                    velocityY = 0;
                    onGround = true;
                    isJumping = false;
                    landed = true;
                }
                if (landed)
                {
                    playerRect = new Rect(playerX, playerY, 20, 20);
                    break;
                }
            }
            if (!onGround)
            {
                isJumping = true;
            }
            // Theme toggle on jump start
            if (currentWeirdMode == WeirdMode.ThemeToggle && !wasJumping && isJumping)
            {
                darkTheme = !darkTheme;
                UpdateTheme();
            }
            wasJumping = isJumping;
            // У2: Invert Controls
            if (currentWeirdMode == WeirdMode.InvertControls && !controlsInverted)
            {
                controlsInverted = true;
                HintText.Text = HintText.Text + "\n(Инверсия активирована!)";
            }
            // У3: Rotate Screen
            if (currentWeirdMode == WeirdMode.RotateScreen && playerX > 200 && rotationAngle == 0)
            {
                rotationAngle = 90;
                GameCanvas.RenderTransform = new RotateTransform(90, 300, 300);
                HintText.Text = HintText.Text + "\n(Экран повернут! Адаптируйся.)";
            }
            // У4: Weird Blocks - fix removal only for blue
            if (currentWeirdMode == WeirdMode.WeirdBlocks)
            {
                for (int i = weirdBlocks.Count - 1; i >= 0; i--)
                {
                    var isBlue = i == 0 || i == 2;
                    if (isBlue && playerRect.IntersectsWith(weirdBlocks[i]))
                    {
                        weirdBlocks.RemoveAt(i);
                    }
                }
                // Sticky only if a block at approx position exists
                var purpleIndex = weirdBlocks.FindIndex(b => Math.Abs(b.X - 250) < 2 && Math.Abs(b.Y - 200) < 2);
                if (purpleIndex >= 0 && playerRect.IntersectsWith(weirdBlocks[purpleIndex]))
                {
                    velocityX *= 0.5;
                }
            }
            // У5: Teleports
            if (currentWeirdMode == WeirdMode.TeleportChaos)
            {
                if (weirdBlocks.Count > 0 && playerRect.IntersectsWith(weirdBlocks[0]))
                {
                    playerX = 300;
                    playerY = 200;
                    playerRect = new Rect(playerX, playerY, 20, 20);
                }
                else if (weirdBlocks.Count > 1 && playerRect.IntersectsWith(weirdBlocks[1]))
                {
                    playerX = 500;
                    playerY = 150;
                    playerRect = new Rect(playerX, playerY, 20, 20);
                }
                else if (weirdBlocks.Count > 2 && playerRect.IntersectsWith(weirdBlocks[2]))
                {
                    playerX = 550;
                    playerY = 130;
                    playerRect = new Rect(playerX, playerY, 20, 20);
                }
            }
            // MirrorWorld: visually mirrored but collisions should use mirrored coordinates
            if (currentWeirdMode == WeirdMode.MirrorWorld)
            {
                // Convert playerX for collision check
                double mirroredX = 600 - playerX - 20;
                playerRect = new Rect(mirroredX, playerY, 20, 20);
            }
            // ChaoticGravity handled above
            // Level 7: Check portal
            if (currentWeirdMode == WeirdMode.MathPortal && !portalRect.IsEmpty && playerRect.IntersectsWith(portalRect))
            {
                LoadLevel(currentLevel + 1);
                return;
            }
            foreach (var spike in spikes)
            {
                if (playerRect.IntersectsWith(spike))
                {
                    LoadLevel(currentLevel);
                    return;
                }
            }
            if (playerRect.IntersectsWith(goalRect))
            {
                LoadLevel(currentLevel + 1);
                return;
            }
            DrawLevel();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.A:
                    movingLeft = true;
                    break;
                case Key.D:
                    movingRight = true;
                    break;
                case Key.Space:
                    if (!isJumping)
                    {
                        velocityY = -16;
                        isJumping = true;
                    }
                    break;
            }
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.A:
                    movingLeft = false;
                    break;
                case Key.D:
                    movingRight = false;
                    break;
            }
        }
    }
}