using System;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using System.Windows.Controls;
using System.Globalization;
using System.Linq;
using System.Windows.Input;

namespace tamagoci
{
    public partial class GameWindow : Window
    {
        private Pet _pet;
        private int _money = 100; // Начальные деньги
        private DispatcherTimer _statusTimer;
        private DispatcherTimer _hatchTimer;
        private DispatcherTimer _sleepTimer; // new
        private DateTime _hatchTime;
        private bool _isHatched = false;

        public GameWindow()
        {
            InitializeComponent();
            _pet = new Pet();
            _hatchTime = DateTime.Now.AddMinutes(0.1); // 2 минуты до вылупления (для теста; измените на 5+ для реальной игры)
            UpdateMoneyUI();

#if DEBUG
            // В режиме отладки показываем панель сразу, чтобы видеть падение статусов
            StatusPanel.Visibility = Visibility.Visible;
            HatchPanel.Visibility = Visibility.Collapsed;
            _isHatched = true;
            SetPetImage("/Images/baby_pet.png", "C:/Users/User/Downloads/baby_pet.png");
            UpdateUI();
            StartStatusTimer();
#else
            StartHatchTimer();
#endif
        }

        private void UpdateMoneyUI()
        {
            MoneyText.Text = $"${_money}";
        }

        private void StartHatchTimer()
        {
            _hatchTimer = new DispatcherTimer();
            _hatchTimer.Interval = TimeSpan.FromSeconds(1); // Обновление каждую секунду
            _hatchTimer.Tick += (s, e) => {
                TimeSpan remaining = _hatchTime - DateTime.Now;
                if (remaining.TotalSeconds <= 0)
                {
                    HatchPet();
                }
                else
                {
                    HatchTimerText.Text = remaining.ToString(@"mm\:ss");
                }
            };
            _hatchTimer.Start();
        }

        private void HatchPet()
        {
            _hatchTimer?.Stop();
            _isHatched = true;
            SetPetImage("/Images/baby_pet.png", "C:/Users/User/Downloads/baby_pet.png");
            HatchPanel.Visibility = Visibility.Collapsed;
            StatusPanel.Visibility = Visibility.Visible;
            UpdateUI();
            StartStatusTimer();
        }

        // New helper: try pack URI then fallback to file path
        private void SetPetImage(string packRelativePath, string fallbackFilePath)
        {
            try
            {
                // Try pack URI (application resource)
                var packUri = new Uri("pack://application:,,," + packRelativePath, UriKind.Absolute);
                PetImage.Source = new BitmapImage(packUri);
                Debug.WriteLine("SetPetImage: loaded from pack URI: " + packUri);
                return;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("SetPetImage: pack URI failed: " + ex.Message);
            }

            try
            {
                if (!string.IsNullOrEmpty(fallbackFilePath))
                {
                    var fileUri = new Uri(fallbackFilePath, UriKind.Absolute);
                    PetImage.Source = new BitmapImage(fileUri);
                    Debug.WriteLine("SetPetImage: loaded from file: " + fileUri);
                    return;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("SetPetImage: file fallback failed: " + ex.Message);
            }

            Debug.WriteLine("SetPetImage: failed to load image for " + packRelativePath + " and fallback " + fallbackFilePath);
        }

        private void UpdateUI()
        {
            if (!_isHatched) return;

            // Initialize numeric inputs from pet statuses
            SetInputValue(HungerInput, _pet.Hunger);
            SetInputValue(HappinessInput, _pet.Happiness);
            SetInputValue(HealthInput, _pet.Health);
            SetInputValue(CleanlinessInput, _pet.Cleanliness);
            SetInputValue(SleepInput, _pet.Sleep);

            // Update progress bars as well
            try
            {
                if (this.FindName("HungerBar") is System.Windows.Controls.ProgressBar hb)
                    hb.Value = Math.Max(0, Math.Min(100, _pet.Hunger));
                if (this.FindName("HappinessBar") is System.Windows.Controls.ProgressBar hab)
                    hab.Value = Math.Max(0, Math.Min(100, _pet.Happiness));
                if (this.FindName("HealthBar") is System.Windows.Controls.ProgressBar heab)
                    heab.Value = Math.Max(0, Math.Min(100, _pet.Health));
                if (this.FindName("CleanlinessBar") is System.Windows.Controls.ProgressBar cb)
                    cb.Value = Math.Max(0, Math.Min(100, _pet.Cleanliness));
                if (this.FindName("SleepBar") is System.Windows.Controls.ProgressBar sb)
                    sb.Value = Math.Max(0, Math.Min(100, _pet.Sleep));
            }
            catch { }

            HungerText.Text = $"{(int)_pet.Hunger}%";
            HappinessText.Text = $"{(int)_pet.Happiness}%";
            HealthText.Text = $"{(int)_pet.Health}%";
            CleanlinessText.Text = $"{(int)_pet.Cleanliness}%";
            SleepText.Text = $"{(int)_pet.Sleep}%";

            // Sleep visuals: if sleeping show sleeping image, otherwise show tired variants based on Sleep level
            if (_pet.IsSleeping)
            {
                SetPetImage("/Images/pet_sleeping.png", null);
            }
            else if (_pet.Sleep <= 15)
            {
                SetPetImage("/Images/pet_exhausted.png", null);
            }
            else if (_pet.Sleep <= 50)
            {
                SetPetImage("/Images/pet_tired.png", null);
            }
            else
            {
                // Выбор изображения: подробнее по грязи (приоритет здоровья -> очень грязный -> грязный -> грустный -> обычный)
                if (_pet.Health < 50)
                {
                    SetPetImage("/Images/sick_pet.png", "C:/Users/User/Downloads/sick_pet.png");
                }
                else if (_pet.Cleanliness < 20)
                {
                    // Очень грязный — можно показать отдельный артефакт (грязные пятна / сильный эффект)
                    SetPetImage("/Images/very_dirty_pet.png", "C:/Users/User/Downloads/very_dirty_pet.png");
                }
                else if (_pet.Cleanliness < 50)
                {
                    // Немного грязный — легкая визуальная смена
                    SetPetImage("/Images/dirty_pet.png", "C:/Users/User/Downloads/dirty_pet.png");
                }
                else if (_pet.Happiness < 50)
                {
                    SetPetImage("/Images/sad_pet.png", "C:/Users/User/Downloads/sad_pet.png");
                }
                else if (_isHatched)
                {
                    SetPetImage("/Images/baby_pet.png", "C:/Users/User/Downloads/baby_pet.png");
                }
            }

            UpdateMoneyUI();
        }

        private void SetInputValue(TextBox box, double value)
        {
            if (box == null) return;
            box.Text = ((int)Math.Max(0, Math.Min(100, value))).ToString(CultureInfo.InvariantCulture);
        }

        private void StartStatusTimer()
        {
            if (_statusTimer != null) return;
            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(10); // Сделал короче для наглядности
            _statusTimer.Tick += (s, e) => {
                _pet.UpdateStatuses(GameSettings.Instance.Difficulty);

                // Removed fast-loss slider adjustments (sliders removed from UI)

                UpdateUI();
                CheckPetStatus();
            };
            _statusTimer.Start();
        }

        private void CheckPetStatus()
        {
            if (_pet.Health <= 0)
            {
                MessageBox.Show("Ваш питомец умер! Игра окончена.");
                _statusTimer.Stop();
                this.Close();
            }
        }

        // Остальные методы без изменений (FeedButton_Click, PlayButton_Click и т.д.)
        private void FeedButton_Click(object sender, RoutedEventArgs e)
        {
            var foodShop = new FoodShopWindow(_money, (cost, foodType) =>
            {
                if (_money >= cost)
                {
                    _money -= cost;
                    _pet.Feed(); // Упрощенно: кормление увеличивает голод независимо от типа еды
                    if (foodType == "Вкусная еда") _pet.Happiness += 10; // Бонус к счастью для специальной еды
                    UpdateUI();
                }
                else
                {
                    MessageBox.Show("Недостаточно денег!");
                }
            });
            foodShop.ShowDialog();
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            var miniGames = new MiniGamesWindow((earnedMoney) =>
            {
                _money += earnedMoney;
                _pet.Play(); // Увеличивает счастье
                UpdateUI();
            });
            miniGames.ShowDialog();
        }

        private void HealButton_Click(object sender, RoutedEventArgs e)
        {
            _pet.Heal();
            UpdateUI();
        }

        private void CleanButton_Click(object sender, RoutedEventArgs e)
        {
            // Вместо мгновенной чистки откроем мини-игру по чистке ламы
            var cleanLlama = new CleanLlamaGameWindow((earned) =>
            {
                // Награда: чистка в мини-игре даёт + к чистоте и небольшое восстановление здоровья
                if (earned > 0)
                {
                    _pet.Clean();
                    _pet.Health = Math.Min(100, _pet.Health + 5);
                }
                UpdateUI();
            });
            cleanLlama.ShowDialog();
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (_statusTimer != null) _statusTimer.Stop();
            if (_hatchTimer != null) _hatchTimer.Stop();
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void SleepButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isHatched) return;
            if (!_pet.IsSleeping)
            {
                StartSleep();
            }
            else
            {
                StopSleep(manualWake: true);
            }
        }

        private void StartSleep()
        {
            _pet.StartSleep();
            // change button text
            try { SleepButton.Content = "Проснуться"; } catch { }

            // Optionally disable other actions to prevent interaction while sleeping
            try
            {
                // Find all buttons in the actions panel except SleepButton and disable them
                var actionButtons = this.DescendantsOfType<System.Windows.Controls.Button>()
                    .Where(b => b.Name != "SleepButton" && b.Name != null);
                foreach (var b in actionButtons)
                {
                    b.IsEnabled = false;
                }
            }
            catch { }

            // Start sleep timer
            if (_sleepTimer == null)
            {
                _sleepTimer = new DispatcherTimer();
                _sleepTimer.Interval = TimeSpan.FromSeconds(1);
                _sleepTimer.Tick += SleepTimer_Tick;
            }
            _sleepTimer.Start();
            UpdateUI();
        }

        private void StopSleep(bool manualWake = false)
        {
            _sleepTimer?.Stop();
            _pet.StopSleep();
            try { SleepButton.Content = "Поспать"; } catch { }

            // Re-enable buttons
            try
            {
                var actionButtons = this.DescendantsOfType<System.Windows.Controls.Button>()
                    .Where(b => b.Name != "SleepButton" && b.Name != null);
                foreach (var b in actionButtons)
                {
                    b.IsEnabled = true;
                }
            }
            catch { }

            UpdateUI();
            if (!manualWake && _pet.Sleep >= 100)
            {
                MessageBox.Show("Питомец полностью отдохнул!");
            }
        }

        private void SleepTimer_Tick(object sender, EventArgs e)
        {
            // Tick sleep on pet
            _pet.SleepTick(1.0);
            UpdateUI();

            // Auto-wake conditions
            if (_pet.Sleep >= 100 || _pet.Hunger <= 0)
            {
                StopSleep(manualWake: false);
            }
        }

        private void StatInput_LostFocus(object sender, RoutedEventArgs e)
        {
            // Apply value from TextBox to the corresponding pet stat
            var textBox = sender as TextBox;
            if (textBox == null) return;

            int value;
            if (!int.TryParse(textBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                // If parsing failed, fallback to current pet value for that field (or 100)
                switch (textBox.Name)
                {
                    case "HungerInput": value = (int)Math.Max(0, Math.Min(100, _pet.Hunger)); break;
                    case "HappinessInput": value = (int)Math.Max(0, Math.Min(100, _pet.Happiness)); break;
                    case "HealthInput": value = (int)Math.Max(0, Math.Min(100, _pet.Health)); break;
                    case "CleanlinessInput": value = (int)Math.Max(0, Math.Min(100, _pet.Cleanliness)); break;
                    case "SleepInput": value = (int)Math.Max(0, Math.Min(100, _pet.Sleep)); break;
                    default: value = 100; break;
                }
            }

            value = Math.Max(0, Math.Min(100, value));

            switch (textBox.Name)
            {
                case "HungerInput": _pet.Hunger = value; break;
                case "HappinessInput": _pet.Happiness = value; break;
                case "HealthInput": _pet.Health = value; break;
                case "CleanlinessInput": _pet.Cleanliness = value; break;
                case "SleepInput": _pet.Sleep = value; break;
            }

            // Update UI to reflect changes
            UpdateUI();
        }

        private void StatInput_KeyDown(object sender, KeyEventArgs e)
        {
            // Пример: если нажата клавиша Enter, применяем значение и убираем фокус с TextBox
            if (e.Key == Key.Enter)
            {
                var textBox = sender as TextBox;
                if (textBox != null)
                {
                    // Move focus to trigger LostFocus handler which applies the value
                    textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                }
            }
        }
    }
}

// Helper extension to find descendants (placed outside class)
public static class VisualTreeHelpers
{
    public static System.Collections.Generic.IEnumerable<T> DescendantsOfType<T>(this DependencyObject root) where T : DependencyObject
    {
        if (root == null) yield break;
        int count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is T t) yield return t;
            foreach (var desc in child.DescendantsOfType<T>()) yield return desc;
        }
    }
}