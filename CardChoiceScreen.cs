using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;

namespace alpha_073_011626
{
    public static class CardChoiceScreen
    {
        private class CardOption
        {
            public string Key;
            public Card Visual;
            public CardOption(string key, Card visual) { Key = key; Visual = visual; }
        }

        // === ВЫБОР ПО ЦЕНЕ ===
        public static void RunCostChoice()
        {
            int[] options = { 1, 2, 4 };
            List<Card> choiceCards = new List<Card>();

            choiceCards.Add(new Card(CardType.Choice_Cost_1, "1 КРОВЬ", 0, 0, 0, 0, null));
            choiceCards.Add(new Card(CardType.Choice_Cost_2, "2 КРОВИ", 0, 0, 0, 0, null));
            choiceCards.Add(new Card(CardType.Choice_Cost_Bone, "КОСТИ", 0, 0, 0, 0, null));

            int selection = RunSelectionLoop(choiceCards, "ВЫБЕРИ ЦЕНУ");
            int selectedCostType = options[selection];
            string rewardName = CardConfig.GetCardByCost(selectedCostType);
            GiveReward(rewardName);
        }

        // === ВЫБОР ПО ПЛЕМЕНИ ===
        public static void RunTribeChoice()
        {
            List<Tribe> allTribes = new List<Tribe>
            {
                Tribe.Canine, Tribe.Avian, Tribe.Insect, Tribe.Reptile, Tribe.Hooved
            };

            Random r = new Random();
            allTribes = allTribes.OrderBy(x => r.Next()).Take(3).ToList();

            List<Card> choiceCards = new List<Card>();
            foreach (var t in allTribes)
            {
                CardType type = CardType.Empty;
                string name = "";
                switch (t)
                {
                    case Tribe.Canine:
                        type = CardType.Choice_Tribe_Canine;
                        name = "ВОЛК";
                        break;
                    case Tribe.Avian:
                        type = CardType.Choice_Tribe_Avian;
                        name = "ПТИЦА";
                        break;
                    case Tribe.Insect:
                        type = CardType.Choice_Tribe_Insect;
                        name = "НАСЕКОМОЕ";
                        break;
                    case Tribe.Reptile:
                        type = CardType.Choice_Tribe_Reptile;
                        name = "РЕПТИЛИЯ";
                        break;
                    case Tribe.Hooved:
                        type = CardType.Choice_Tribe_Hooved;
                        name = "КОПЫТНОЕ";
                        break;
                }
                choiceCards.Add(new Card(type, name, 0, 0, 0, 0, null));
            }

            int selection = RunSelectionLoop(choiceCards, "ВЫБЕРИ ПЛЕМЯ");
            Tribe selectedTribe = allTribes[selection];
            string rewardName = CardConfig.GetCardByTribe(selectedTribe);
            GiveReward(rewardName);
        }

        // === НОВЫЙ МЕТОД: УЛУЧШЕННАЯ НАГРАДА (ДЛЯ ПЕЩЕРЫ) ===
        public static void RunEnhancedCardReward(string title = "ДАР ТЬМЫ: МУТАЦИЯ")
        {
            List<Card> options = new List<Card>();
            for (int i = 0; i < 3; i++)
            {
                options.Add(GenerateMutatedCard());
            }
            RunEnhancedSelectionLoop(options, title);
        }

        private static Card GenerateMutatedCard()
        {
            Random r = new Random();

            // Берем базу (обычно обычную карту, которую мы усилим)
            string baseName = CardConfig.GetRandomCards(1, CardRarity.Common)[0];
            Card card = Card.CreateFromName(baseName);

            // Логика вероятностей сигилов
            int roll = r.Next(100);
            int extraSigils = 0;

            if (roll < 45) extraSigils = 1;       // 45% - 1 сигил
            else if (roll < 80) extraSigils = 2;  // 35% - 2 сигила
            else if (roll < 95) extraSigils = 3;  // 15% - 3 сигила
            else if (roll < 99) extraSigils = 4;  // 4%  - 4 сигила
            else extraSigils = 5;                 // 1%  - 5 сигилов

            // Пул полезных способностей
            List<Ability> pool = new List<Ability>
            {
                Ability.Airborne, Ability.Deathtouch, Ability.MightyLeap,
                Ability.BifurcatedStrike, Ability.DoubleStrike, Ability.Unkillable,
                Ability.SharpQuills, Ability.Guardian, Ability.Sprinter,
                Ability.BoneKing, Ability.Hoarder, Ability.Leader,
                Ability.CorpseEater, Ability.SteelTrap, Ability.TrifurcatedStrike,
                Ability.MadeOfStone, Ability.Fledgling, Ability.TouchOfDeath // TouchOfDeath - это яд, если он так назван в enum
            };

            // Убедимся, что Deathtouch есть в пуле, если TouchOfDeath нет
            if (!pool.Contains(Ability.Deathtouch)) pool.Add(Ability.Deathtouch);

            for (int i = 0; i < extraSigils; i++)
            {
                var available = pool.Where(a => !card.Abilities.Contains(a)).ToList();
                if (available.Count == 0) break;
                Ability newAbility = available[r.Next(available.Count)];
                card.Abilities.Add(newAbility);
            }

            // Помечаем карту плюсиком
            card.Name = $"{card.Name}+";

            // Если много сигилов, считаем её редкой визуально
            if (extraSigils >= 3) card.Rarity = CardRarity.Rare;

            return card;
        }

        private static void RunEnhancedSelectionLoop(List<Card> visualOptions, string title)
        {
            int selection = 0;
            bool chosen = false;

            while (!chosen)
            {
                Graphics.ClearArea(0, 10, Graphics.Width, 30);
                DrawHeader(title);

                int gap = 18;
                int totalWidth = ((visualOptions.Count - 1) * gap) + 12;
                int startX = (Graphics.Width / 2) - (totalWidth / 2);
                int cardY = 14;

                for (int i = 0; i < visualOptions.Count; i++)
                {
                    int cardX = startX + (i * gap);
                    if (i == selection) DrawSelectionFrame(cardX, cardY);

                    // Отрисовка карты
                    CardRenderer.RenderCardRow(new Card[] { visualOptions[i] }, cardY, (i == selection) ? 0 : -1, null, cardX);

                    // Инфо о сигилах
                    int sigilCount = visualOptions[i].Abilities.Count;
                    ConsoleColor color = sigilCount >= 4 ? ConsoleColor.Red : (sigilCount == 3 ? ConsoleColor.Yellow : ConsoleColor.Gray);
                    Layout.WriteAt(cardX + 2, cardY + 11, $"{sigilCount} СПОСОБН.", color);
                }

                DrawDescriptionBox(visualOptions[selection]);
                Layout.WriteAt(Graphics.Width / 2 - 20, 42, "[ENTER] ВЫБРАТЬ МОДИФИКАЦИЮ", ConsoleColor.Green);

                Graphics.Display();
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.LeftArrow)
                {
                    selection--;
                    if (selection < 0) selection = visualOptions.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    selection++;
                    if (selection >= visualOptions.Count) selection = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    GiveEnhancedReward(visualOptions[selection]);
                    chosen = true;
                }
            }

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
        }

        private static void GiveEnhancedReward(Card card)
        {
            string finalName = card.Name;
            int counter = 1;

            // Генерируем уникальное имя, чтобы не перезаписать другую мутировавшую карту
            while (CardConfig.CardDefinitions.ContainsKey(finalName))
            {
                finalName = $"{card.Name.TrimEnd('+')}+{counter}";
                counter++;
            }
            card.Name = finalName;

            // Регистрируем новую карту в базе данных игры
            CardConfig.CardDefinitions[finalName] = new CardDefinition(
                card.Type, card.Name, card.Attack, card.Health, card.Cost, card.BloodCost,
                card.Abilities, card.Tribe, card.Rarity
            );

            Game.RunDeck.Add(finalName);

            // Если карта супер-редкая, добавляем в список полученных
            if (card.Abilities.Count >= 3 && !Game.ObtainedRareCards.Contains(finalName))
            {
                Game.ObtainedRareCards.Add(finalName);
            }

            ShowRewardAnimation(card, $"МУТАЦИЯ: {finalName.ToUpper()}");
        }

        // === СТАНДАРТНЫЕ НАГРАДЫ ===
        public static void RunRareCardReward(string title = "ВЫБЕРИ РЕДКОЕ СУЩЕСТВО.")
        {
            List<string> options = CardConfig.GetRandomCards(3, CardRarity.Rare);

            // Если редких карт мало (игрок все собрал), добиваем обычными
            while (options.Count < 3)
            {
                var filler = CardConfig.GetRandomCards(1, CardRarity.Common);
                if (filler.Count > 0) options.Add(filler[0]);
                else break;
            }

            RunInternal(options, title);
        }

        public static void RunCommonCardReward(string title = "ВЫБЕРИ СУЩЕСТВО.")
        {
            List<string> options = CardConfig.GetRandomCards(3, CardRarity.Common);
            RunInternal(options, title);
        }

        private static int RunSelectionLoop(List<Card> visualOptions, string title)
        {
            int selection = 0;
            while (true)
            {
                Graphics.ClearArea(0, 10, Graphics.Width, 30);
                DrawHeader(title);
                int cardWidth = 12;
                int gap = 18;
                int totalWidth = ((visualOptions.Count - 1) * gap) + cardWidth;
                int startX = (Graphics.Width / 2) - (totalWidth / 2);
                int cardY = 14;

                for (int i = 0; i < visualOptions.Count; i++)
                {
                    int cardX = startX + (i * gap);
                    if (i == selection) DrawSelectionFrame(cardX, cardY);
                    CardRenderer.RenderCardRow(new Card[] { visualOptions[i] }, cardY, (i == selection) ? 0 : -1, null, cardX);
                }

                Graphics.Display();
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.LeftArrow)
                {
                    selection--;
                    if (selection < 0) selection = visualOptions.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    selection++;
                    if (selection >= visualOptions.Count) selection = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return selection;
                }
            }
        }

        private static void GiveReward(string cardName)
        {
            Card c = Card.CreateFromName(cardName);
            Game.RunDeck.Add(cardName);

            // --- УНИКАЛЬНОСТЬ РЕДКИХ КАРТ ---
            if (c.Rarity == CardRarity.Rare)
            {
                if (!Game.ObtainedRareCards.Contains(cardName))
                {
                    Game.ObtainedRareCards.Add(cardName);
                }
            }
            // -------------------------------

            ShowRewardAnimation(c, $"ВЫПАЛО: {c.Name.ToUpper()}");
        }

        private static void ShowRewardAnimation(Card c, string text)
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            int centerX = Graphics.Width / 2;
            Layout.WriteAt(centerX - 10, 18, text, ConsoleColor.Green);
            CardRenderer.RenderCardRow(new Card[] { c }, 20, 0, null, centerX - 6);
            Graphics.Display();
            Thread.Sleep(800);
            Dialog_system.DialogueSystem.PrintDialogue($"Ты берешь {c.Name.ToUpper()}.");
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
        }

        private static void RunInternal(List<string> cardNames, string title)
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            List<CardOption> validOptions = new List<CardOption>();
            foreach (var key in cardNames) validOptions.Add(new CardOption(key, Card.CreateFromName(key)));
            if (validOptions.Count == 0) return;

            int selection = 0;
            bool chosen = false;

            while (!chosen)
            {
                Graphics.ClearArea(0, 10, Graphics.Width, 30);
                DrawHeader(title);
                int gap = 18;
                int totalWidth = ((validOptions.Count - 1) * gap) + 12;
                int startX = (Graphics.Width / 2) - (totalWidth / 2);
                int cardY = 14;

                for (int i = 0; i < validOptions.Count; i++)
                {
                    int cardX = startX + (i * gap);
                    if (i == selection) DrawSelectionFrame(cardX, cardY);
                    CardRenderer.RenderCardRow(new Card[] { validOptions[i].Visual }, cardY, (i == selection) ? 0 : -1, null, cardX);
                }

                DrawDescriptionBox(validOptions[selection].Visual);
                Graphics.Display();
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.LeftArrow)
                {
                    selection--;
                    if (selection < 0) selection = validOptions.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    selection++;
                    if (selection >= validOptions.Count) selection = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    GiveReward(validOptions[selection].Key);
                    chosen = true;
                }
            }

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
        }

        private static void DrawHeader(string title)
        {
            int centerX = Graphics.Width / 2;
            int lineLen = 40;
            string line = new string('═', lineLen);

            Layout.WriteAt(centerX - (lineLen / 2), 6, line, ConsoleColor.White);
            int titleX = centerX - (title.Length / 2);
            Layout.WriteAt(titleX, 7, title, ConsoleColor.Yellow);
            Layout.WriteAt(centerX - (lineLen / 2), 8, line, ConsoleColor.White);
        }

        private static void DrawSelectionFrame(int x, int y)
        {
            ConsoleColor color = ConsoleColor.Cyan;
            int frameX = x - 2;
            int frameY = y - 1;

            Layout.WriteAt(frameX, frameY, "╔═════════════╗", color);
            for (int i = 0; i < 10; i++)
            {
                Layout.WriteAt(frameX, frameY + 1 + i, "║", color);
                Layout.WriteAt(frameX + 14, frameY + 1 + i, "║", color);
            }
            Layout.WriteAt(frameX, frameY + 11, "╚═════════════╝", color);
            Layout.WriteAt(x + 5, y - 2, "▼", ConsoleColor.Cyan);
        }

        private static void DrawDescriptionBox(Card card)
        {
            int boxY = 28;
            int width = 80;
            int startX = (Graphics.Width / 2) - (width / 2);

            string desc = GetDescription(card);
            string rarityText = card.Rarity == CardRarity.Rare ? " (РЕДКАЯ)" : "";
            string stats = $"{card.Attack} УРОН | {card.Health} ЖИЗНЬ{rarityText}";

            Layout.WriteAt(startX, boxY, "╔══ ", ConsoleColor.White);
            Layout.WriteAt(startX + 4, boxY, card.Name.ToUpper(), ConsoleColor.White);

            int statStart = startX + width - stats.Length - 4;
            ConsoleColor statsColor = card.Rarity == CardRarity.Rare ? ConsoleColor.Magenta : ConsoleColor.Red;
            Layout.WriteAt(statStart, boxY, stats, statsColor);
            Layout.WriteAt(startX + width - 3, boxY, "══╗", ConsoleColor.White);

            Layout.WriteAt(startX, boxY + 1, "║", ConsoleColor.White);
            Layout.WriteAt(startX + width - 1, boxY + 1, "║", ConsoleColor.White);

            Layout.WriteAt(startX + 2, boxY + 2, desc, ConsoleColor.Gray);
            string bottomLine = new string('═', width - 2);
            Layout.WriteAt(startX, boxY + 3, $"╚{bottomLine}╝", ConsoleColor.White);
        }

        private static string GetDescription(Card c)
        {
            string tribes = c.Tribe != Tribe.None ? $" [Племя: {c.Tribe}]" : "";
            if (c.Abilities.Count > 0)
            {
                List<string> abilityNames = c.Abilities.Select(a => a.ToString()).ToList();
                string ab = string.Join(", ", abilityNames);
                if (ab.Length > 70) ab = ab.Substring(0, 67) + "...";
                return $"СИГИЛЫ: {ab}{tribes}";
            }
            return $"Обычное существо.{tribes}";
        }
    }
}