using System;

namespace tamagoci
{
    public class Pet
    {
        public double Hunger { get; set; } = 100;
        public double Happiness { get; set; } = 100;
        public double Health { get; set; } = 100;
        public double Sleep { get; set; } = 100;
        public double Cleanliness { get; set; } = 100; // Добавлен чистота для кнопки "Чистить"

        private Random _random = new Random();

        // Sleep mechanics
        public bool IsSleeping { get; private set; } = false;
        private double _sleepRecoveryRatePerSecond = 4.0; // % per second while sleeping (tunable)
        private double _sleepHungerDrainPerSecond = 0.5; // hunger lost per second while sleeping
        private double _sleepHealthRecoveryPerSecond = 0.5; // small health recovery while sleeping

        public void UpdateStatuses(int difficulty)
        {
            if (IsSleeping)
            {
                // When sleeping, regular degradation is suspended; handled by SleepTick
                return;
            }

            // Более предсказуемая и видимая деградация: уменьшаем несколько показателей за тик
            // difficulty: 0 (легкий) .. 2 (сложный)
            double baseDecrease = 1.0 + difficulty * 1.0; // 1..3

            // Небольшая случайная вариация, чтобы не было полностью монотонно
            double variance = (_random.NextDouble() - 0.5) * 0.4; // -0.2 .. +0.2

            double hungerLoss = Math.Max(0.2, baseDecrease * 1.2 + variance);
            double happinessLoss = Math.Max(0.1, baseDecrease * 0.8 + variance * 0.5);
            double sleepLoss = Math.Max(0.1, baseDecrease * 0.9 + variance * 0.4);
            double cleanlinessLoss = Math.Max(0.1, baseDecrease * 0.7 + variance * 0.3);

            // Применяем падения
            Hunger = Math.Max(0, Hunger - hungerLoss);
            Happiness = Math.Max(0, Happiness - happinessLoss);
            Sleep = Math.Max(0, Sleep - sleepLoss);
            Cleanliness = Math.Max(0, Cleanliness - cleanlinessLoss);

            // Здоровье снижается в зависимости от критических показателей
            double healthLoss = 0.0;
            if (Hunger < 50) healthLoss += (50 - Hunger) / 200.0; // до ~0.25
            if (Cleanliness < 50) healthLoss += (50 - Cleanliness) / 300.0; // до ~0.17
            // небольшая естественная потеря
            healthLoss += baseDecrease * 0.1 + Math.Abs(variance) * 0.1;

            Health = Math.Max(0, Health - healthLoss);
        }

        public void Feed()
        {
            Hunger = Math.Min(100, Hunger + 20 + _random.NextDouble() * 10);
            Sleep = Math.Max(0, Sleep + 10);
        }

        public void Play()
        {
            Happiness = Math.Min(100, Happiness + 15 + _random.NextDouble() * 10);
            Sleep = Math.Max(0, Sleep - 5); // Игра утомляет
        }

        public void Heal()
        {
            Health = Math.Min(100, Health + 25 + _random.NextDouble() * 10);
        }

        public void Clean()
        {
            Cleanliness = Math.Min(100, Cleanliness + 30 + _random.NextDouble() * 10);
            // Чистка может улучшить здоровье
            Health = Math.Min(100, Health + 5);
        }

        // Start sleeping: sets sleeping state
        public void StartSleep()
        {
            if (IsSleeping) return;
            IsSleeping = true;
        }

        // Stop sleeping: ends sleeping state
        public void StopSleep()
        {
            if (!IsSleeping) return;
            IsSleeping = false;
        }

        // Call each second while sleeping to recover sleep and health and slightly drain hunger
        public void SleepTick(double seconds = 1.0)
        {
            if (!IsSleeping) return;
            double sleepGain = _sleepRecoveryRatePerSecond * seconds;
            double hungerLoss = _sleepHungerDrainPerSecond * seconds;
            double healthGain = _sleepHealthRecoveryPerSecond * seconds;

            Sleep = Math.Min(100, Sleep + sleepGain);
            Hunger = Math.Max(0, Hunger - hungerLoss);
            Health = Math.Min(100, Health + healthGain);

            // Very rested pet gets a small happiness bonus
            if (Sleep >= 95)
            {
                Happiness = Math.Min(100, Happiness + 0.2 * seconds);
            }
        }
    }
}