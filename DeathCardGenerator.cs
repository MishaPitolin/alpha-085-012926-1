using System;
using System.Collections.Generic;

namespace alpha_073_011626
{
    public static class DeathCardGenerator
    {
        private static readonly Random Rng = new Random();

        // Имена предыдущих "проигравших" (лорные имена из Inscryption)
        private static readonly string[] DeadChallengers =
        {
            "KAYCEE", "LUKE", "REGGIE", "KAMDIN",
            "P03", "GRIMORA", "MAGNIFICUS", "LES",
            "LOUIS", "SAWYER", "ROYAL"
        };

        /// <summary>
        /// Создает процедурно сгенерированную Карту Смерти.
        /// </summary>
        public static Card Generate()
        {
            // 1. Базовая болванка
            Card card = Card.CreateFromName("карта смерти"); // "карта смерти" должна быть определена в CardConfig как шаблон

            // Если шаблон не найден, создаем вручную, чтобы не упало
            if (card.Type == CardType.Empty)
            {
                card = new Card(CardType.Useless, "ПОГИБШИЙ", 1, 1, 0, 0, new List<Ability>());
            }

            // Присваиваем специальный тип для отрисовки (портрет черепа)
            // Убедитесь, что вы добавили DeathCard в enum CardType в CardConfig.cs!
            // card.Type = CardType.DeathCard; 

            // 2. ИМЯ (Выбор "Погибшего")
            card.Name = DeadChallengers[Rng.Next(DeadChallengers.Length)];

            // 3. ЦЕНА (Эмуляция выбора карты цены)
            // 20% - бесплатно, 50% - 1 кровь, 20% - 2 крови, 10% - кости
            int costRoll = Rng.Next(100);
            if (costRoll < 20)
            {
                card.BloodCost = 0;
                card.Cost = 0;
            }
            else if (costRoll < 70)
            {
                card.BloodCost = 1;
            }
            else if (costRoll < 90)
            {
                card.BloodCost = 2;
            }
            else
            {
                card.BloodCost = 0;
                card.Cost = Rng.Next(2, 6); // 2-5 костей
            }

            // 4. СТАТЫ (Эмуляция выбора карты характеристик)
            // Чем дороже карта, тем сильнее она может быть.
            int powerBudget;

            if (card.BloodCost == 0 && card.Cost == 0) powerBudget = Rng.Next(3, 6);   // Бесплатная: 1/2, 2/1, 2/2
            else if (card.BloodCost == 1) powerBudget = Rng.Next(5, 9);   // 1 кровь: 3/3, 4/2, 2/5
            else if (card.BloodCost >= 2) powerBudget = Rng.Next(8, 14);  // 2 крови: 5/5, 7/3
            else powerBudget = Rng.Next(4, 8);   // Кости

            // Распределяем бюджет между атакой и здоровьем
            // Атака минимум 1, Здоровье минимум 1
            card.Attack = Rng.Next(1, powerBudget);
            card.Health = powerBudget - card.Attack;

            // Защита от 0 здоровья
            if (card.Health <= 0)
            {
                card.Health = 1;
                // Если бюджет был маленьким, атака может упасть, это ок
                if (card.Attack > 1) card.Attack--;
            }

            card.DisplayAttack = card.Attack;

            // 5. СПОСОБНОСТИ (Эмуляция выбора карты сигилов)
            // Берем 1 или 2 способности из пула сильных эффектов
            Ability[] pool =
            {
                Ability.Airborne,          // Полет
                Ability.BifurcatedStrike,  // Двойной удар (влево-вправо)
                Ability.DoubleStrike,      // Двойной удар (вперед)
                Ability.TrifurcatedStrike, // Тройной удар
                Ability.Unkillable,        // Бессмертие
                Ability.SharpQuills,       // Шипы
                Ability.MightyLeap,        // Прыжок
                Ability.Deathtouch,        // Яд
                Ability.Leader,            // Вожак
                Ability.MadeOfStone,       // Камень (иммунитет)
                Ability.CorpseEater        // Трупоед
            };

            int sigilCount = Rng.Next(1, 100) < 40 ? 2 : 1; // 40% шанс на 2 сигила

            for (int i = 0; i < sigilCount; i++)
            {
                Ability chosen = pool[Rng.Next(pool.Length)];

                // Проверка на совместимость (например, не давать Полет и Прыжок одновременно, хотя это не критично)
                if (!card.Abilities.Contains(chosen))
                {
                    card.Abilities.Add(chosen);
                }
            }

            // Если это карта "P03", добавим ей механический оттенок (для пасхалки)
            if (card.Name == "P03")
            {
                card.Cost = 3; // Энергии нет, пусть стоит костей
                card.BloodCost = 0;
            }

            return card;
        }
    }
}