using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tamagoci;

namespace tamagoci.Tests
{
    [TestClass]
    public class PetTests
    {
        [TestMethod]
        public void Feed_IncreasesHungerAndSleep()
        {
            var pet = new Pet();
            pet.Hunger = 30;
            pet.Sleep = 40;

            pet.Feed();

            // Feed добавляет минимум +20 к Hunger и +10 к Sleep
            Assert.IsTrue(pet.Hunger >= 50, "Hunger должен увеличиться минимум на 20.");
            Assert.IsTrue(pet.Sleep >= 50, "Sleep должен увеличиться минимум на 10.");
        }

        [TestMethod]
        public void Play_IncreasesHappiness_And_DecreasesSleep()
        {
            var pet = new Pet();
            pet.Happiness = 20;
            pet.Sleep = 80;

            pet.Play();

            // Play добавляет минимум +15 к Happiness и уменьшает Sleep на ровно 5
            Assert.IsTrue(pet.Happiness >= 35, "Happiness должен увеличиться минимум на 15.");
            Assert.IsTrue(pet.Sleep <= 75, "Sleep должен уменьшиться минимум на 5.");
        }

        [TestMethod]
        public void Heal_IncreasesHealth()
        {
            var pet = new Pet();
            pet.Health = 10;

            pet.Heal();

            // Heal добавляет минимум +25 к Health
            Assert.IsTrue(pet.Health >= 35, "Health должен увеличиться минимум на 25.");
        }

        [TestMethod]
        public void Clean_IncreasesCleanliness_And_HealthBonus()
        {
            var pet = new Pet();
            pet.Cleanliness = 10;
            pet.Health = 40;

            pet.Clean();

            // Cleanliness +30..+40, Health +5
            Assert.IsTrue(pet.Cleanliness >= 40, "Cleanliness должен увеличиться минимум на 30.");
            Assert.IsTrue(pet.Health >= 45, "Health должен увеличиться минимум на 5 при чистке.");
        }

        [TestMethod]
        public void Sleep_StartsAndTickRestoresSleep_AndAffectsHungerAndHealth()
        {
            var pet = new Pet();
            pet.Sleep = 50;
            pet.Hunger = 50;
            pet.Health = 40;

            pet.StartSleep();
            Assert.IsTrue(pet.IsSleeping, "Pet должен быть в состоянии сна после StartSleep().");

            // Применим тик сна на 2 секунды — ожидаем рост Sleep и Health, снижение Hunger
            pet.SleepTick(2.0);

            Assert.IsTrue(pet.Sleep > 50, "Sleep должен увеличиться во время сна.");
            Assert.IsTrue(pet.Health > 40, "Health должен немного восстановиться во время сна.");
            Assert.IsTrue(pet.Hunger < 50, "Hunger должен немного уменьшиться во время сна.");

            pet.StopSleep();
            Assert.IsFalse(pet.IsSleeping, "Pet не должен быть в состоянии сна после StopSleep().");
        }

        [TestMethod]
        public void UpdateStatuses_WhenNeglected_EventuallyKillsPet()
        {
            var pet = new Pet();

            // Подготовим питомца к быстрой гибели: почти нет здоровья и критические показатели
            pet.Health = 1.0;
            pet.Hunger = 0.0;
            pet.Cleanliness = 0.0;
            pet.Sleep = 0.0;
            pet.Happiness = 0.0;

            // Выполним несколько апдейтов — на повышенной сложности падение быстрее
            bool died = false;
            for (int i = 0; i < 200; i++)
            {
                pet.UpdateStatuses(difficulty: 2);
                if (pet.Health <= 0.0)
                {
                    died = true;
                    break;
                }
            }

            Assert.IsTrue(died, "Ожидалось, что при пренебрежении питомец погибнет (Health <= 0).");
        }

        [TestMethod]
        public void UpdateStatuses_ReducesStatsWhenAwake()
        {
            var pet = new Pet();
            pet.Hunger = 100;
            pet.Sleep = 100;
            pet.Cleanliness = 100;
            pet.Happiness = 100;
            pet.Health = 100;

            pet.UpdateStatuses(difficulty: 1);

            // После одного тика некоторые показатели должны уменьшиться (не увеличиться)
            Assert.IsTrue(pet.Hunger < 100 || pet.Sleep < 100 || pet.Cleanliness < 100 || pet.Happiness < 100 || pet.Health < 100,
                "После UpdateStatuses хотя бы один показатель должен упасть.");
        }
    }
}
