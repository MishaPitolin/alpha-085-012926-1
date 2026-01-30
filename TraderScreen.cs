using alpha_073_011626;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public static class TraderScreen
    {
        private class PeltOption
        {
            public Card CardVisual;
            public int Tier;
            public int Count;
            public string Name;

            public PeltOption(string name, int tier, int count)
            {
                Name = name;
                CardVisual = Card.CreateFromName(name);
                Tier = tier;
                Count = count;
            }
        }

        public static void Run()
        {
            // Установка лица
            Dialog_system.CurrentFace = FaceType.Trader;

            while (true)
            {
                List<string> deck = Game.RunDeck;
                int rabbitCount = deck.Count(x => x.Equals("шкура кролика", StringComparison.OrdinalIgnoreCase));
                int wolfCount = deck.Count(x => x.Equals("шкура волка", StringComparison.OrdinalIgnoreCase));
                int goldCount = deck.Count(x => x.Equals("золотая шкура", StringComparison.OrdinalIgnoreCase));

                if (rabbitCount + wolfCount + goldCount == 0)
                {
                    Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                    Dialog_system.DrawFace(FaceType.Trader);

                    // Очищаем зону диалога, чтобы текст читался
                    Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);
                    Dialog_system.DialogueSystem.PrintDialogue("У тебя больше нет шкур. Уходи.");

                    // Возврат
                    Dialog_system.CurrentFace = FaceType.Leshy;
                    return;
                }

                List<PeltOption> options = new List<PeltOption>();
                if (rabbitCount > 0) options.Add(new PeltOption("шкура кролика", 1, rabbitCount));
                if (wolfCount > 0) options.Add(new PeltOption("шкура волка", 2, wolfCount));
                if (goldCount > 0) options.Add(new PeltOption("золотая шкура", 3, goldCount));

                PeltOption selectedOption = SelectPeltVisual(options);
                if (selectedOption == null) break;

                TradeSession(selectedOption.Name, selectedOption.Tier);
            }

            // Возврат
            Dialog_system.CurrentFace = FaceType.Leshy;
        }

        private static PeltOption SelectPeltVisual(List<PeltOption> options)
        {
            int selection = 0;
            while (true)
            {
                Graphics.ResetBuffer();

                // 1. Рисуем лицо на фоне
                Dialog_system.DrawFace(FaceType.Trader);

                // 2. ВАЖНО: Очищаем зону под карты и текст (все что ниже носа)
                Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

                int centerX = Layout.BoardX;
                // Текст перенесен ниже (Y=13), чтобы не перекрывать лицо
                Layout.WriteAt(centerX, 13, "ТОРГОВКА: ПОКАЖИ МНЕ ТОВАР", ConsoleColor.Yellow, ConsoleColor.Black);

                int gap = 16;
                int totalWidth = ((options.Count - 1) * gap) + 12;
                int startX = (Graphics.Width / 2) - (totalWidth / 2);
                int cardY = 17;

                for (int i = 0; i < options.Count; i++)
                {
                    int x = startX + (i * gap);
                    PeltOption opt = options[i];
                    int selIndex = (i == selection) ? 0 : -1;

                    CardRenderer.RenderCardRow(new Card[] { opt.CardVisual }, cardY, selIndex, null, x);

                    string countText = $"x{opt.Count}";
                    ConsoleColor countColor = (i == selection) ? ConsoleColor.White : ConsoleColor.Gray;
                    Layout.WriteAt(x + 5, cardY + 11, countText, countColor);

                    if (i == selection)
                    {
                        Layout.WriteAt(x + 5, cardY - 2, "▼", ConsoleColor.Cyan);
                        string rewardText = "";
                        switch (opt.Tier)
                        {
                            case 1: rewardText = "НАГРАДА: ОБЫЧНЫЕ"; break;
                            case 2: rewardText = "НАГРАДА: С СПОСОБНОСТЯМИ"; break;
                            case 3: rewardText = "НАГРАДА: РЕДКИЕ"; break;
                        }
                        Layout.WriteAt(centerX - (rewardText.Length / 2), cardY + 14, rewardText, ConsoleColor.Cyan);
                    }
                }
                Layout.WriteAt(centerX - 20, 38, "[СТРЕЛКИ] Выбор | [ENTER] Обменять | [BACKSPACE] Уйти", ConsoleColor.Gray);
                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow) { selection--; if (selection < 0) selection = options.Count - 1; }
                else if (key == ConsoleKey.RightArrow) { selection++; if (selection >= options.Count) selection = 0; }
                else if (key == ConsoleKey.Backspace || key == ConsoleKey.Escape) return null;
                else if (key == ConsoleKey.Enter) return options[selection];
            }
        }

        private static void TradeSession(string peltName, int tier)
        {
            List<Card> goods = GenerateGoods(tier);
            int selection = 0;
            bool shopping = true;

            while (shopping)
            {
                Graphics.ResetBuffer();

                // 1. Лицо
                Dialog_system.DrawFace(FaceType.Trader);

                // 2. Очистка зоны интерфейса
                Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

                Layout.WriteAt(Layout.BoardX, 13, $"ВЫБЕРИ КАРТУ ЗА {peltName.ToUpper()}", ConsoleColor.Cyan, ConsoleColor.Black);

                RenderGoodsGrid(goods, selection);
                Layout.WriteAt(Layout.BoardX, 40, "[СТРЕЛКИ] Выбор | [ENTER] Купить | [BACKSPACE] Назад", ConsoleColor.Gray);

                Graphics.Display();
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.LeftArrow) { selection--; if (selection < 0) selection = goods.Count - 1; }
                else if (key == ConsoleKey.RightArrow) { selection++; if (selection >= goods.Count) selection = 0; }
                else if (key == ConsoleKey.UpArrow) { if (selection >= 4) selection -= 4; }
                else if (key == ConsoleKey.DownArrow) { if (selection + 4 < goods.Count) selection += 4; }
                else if (key == ConsoleKey.Backspace) { shopping = false; }
                else if (key == ConsoleKey.Enter)
                {
                    Card chosenCard = goods[selection];

                    var pelt = Game.RunDeck.First(x => x.Equals(peltName, StringComparison.OrdinalIgnoreCase));
                    Game.RunDeck.Remove(pelt);

                    if (!CardConfig.CardDefinitions.ContainsKey(chosenCard.Name))
                    {
                        CardConfig.CardDefinitions[chosenCard.Name] = new CardDefinition(
                            chosenCard.Type, chosenCard.Name, chosenCard.Attack, chosenCard.Health,
                            chosenCard.Cost, chosenCard.BloodCost, chosenCard.Abilities, chosenCard.Tribe);
                    }

                    Game.RunDeck.Add(chosenCard.Name);

                    // --- РЕГИСТРАЦИЯ УНИКАЛЬНОЙ КАРТЫ ---
                    if (chosenCard.Rarity == CardRarity.Rare)
                    {
                        if (!Game.ObtainedRareCards.Contains(chosenCard.Name))
                        {
                            Game.ObtainedRareCards.Add(chosenCard.Name);
                        }
                    }
                    // ------------------------------------

                    Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                    Dialog_system.DrawFace(FaceType.Trader);
                    // Очистка для сообщения
                    Graphics.ClearArea(0, 12, Graphics.Width, 30);

                    Layout.WriteAt(Layout.BoardX, 15, "СДЕЛКА СОВЕРШЕНА", ConsoleColor.Green);
                    CardRenderer.RenderCardRow(new Card[] { chosenCard }, 18, 0, null, Layout.BoardX);
                    Graphics.Display();
                    Thread.Sleep(1000);

                    shopping = false;
                }
            }
        }

        private static void RenderGoodsGrid(List<Card> cards, int selectedIndex)
        {
            int startX = Layout.BoardX - 18;
            int startY = 16;
            int gapX = 14;
            int gapY = 13;

            for (int i = 0; i < cards.Count; i++)
            {
                int row = i / 4;
                int col = i % 4;
                int x = startX + (col * gapX);
                int y = startY + (row * gapY);
                int sel = (i == selectedIndex) ? 0 : -1;
                CardRenderer.RenderCardRow(new Card[] { cards[i] }, y, sel, null, x);
            }
        }

        private static List<Card> GenerateGoods(int tier)
        {
            List<Card> result = new List<Card>();
            Random r = new Random();

            if (tier == 1)
            {
                List<string> names = CardConfig.GetRandomCards(8, CardRarity.Common);
                foreach (var n in names) result.Add(Card.CreateFromName(n));
            }
            else if (tier == 2)
            {
                List<string> names = CardConfig.GetRandomCards(8, CardRarity.Common);
                Ability[] bonusSigils = {
                    Ability.Airborne, Ability.Deathtouch, Ability.AntBased,
                    Ability.SharpQuills, Ability.Guardian, Ability.Sprinter,
                    Ability.Unkillable, Ability.BifurcatedStrike, Ability.MightyLeap,
                    Ability.Hefty, Ability.CorpseEater, Ability.SteelTrap,
                    Ability.Leader, Ability.Fledgling
                };

                foreach (var n in names)
                {
                    Card c = Card.CreateFromName(n);
                    int safety = 0;
                    while (c.Abilities.Count < 2 && safety < 20)
                    {
                        Ability newAbi = bonusSigils[r.Next(bonusSigils.Length)];
                        if (!c.Abilities.Contains(newAbi)) c.Abilities.Add(newAbi);
                        safety++;
                    }
                    c.Name = c.Name + "+";
                    result.Add(c);
                }
            }
            else if (tier == 3)
            {
                // ИСПОЛЬЗУЕМ ОБНОВЛЕННЫЙ МЕТОД ГЕНЕРАЦИИ (ИСКЛЮЧАЕТ ПОВТОРКИ)
                List<string> names = CardConfig.GetRandomCards(4, CardRarity.Rare);

                // Если редких карт мало (все собраны), добиваем обычными
                while (names.Count < 4)
                {
                    var filler = CardConfig.GetRandomCards(1, CardRarity.Common);
                    if (filler.Count > 0) names.Add(filler[0]); else break;
                }

                foreach (var n in names) result.Add(Card.CreateFromName(n));
            }
            return result;
        }
    }
}