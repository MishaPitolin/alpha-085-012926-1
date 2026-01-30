using System;
using System.Collections.Generic;
using System.Linq; // Обязательно для FirstOrDefault
using System.Threading;

namespace alpha_073_011626
{
    public static class SacrificeScreen
    {
        private const int TOP_CARD_Y = 8;
        private const int BOTTOM_CARD_Y = 24;

        public static void Run()
        {
            RenderAltarScene(null, null, "Камни жаждут крови...");
            Thread.Sleep(1500);

            List<Card> deck = GetDeckCards();
            var validDonors = deck.Where(c => c.Abilities.Count > 0 && !IsForbidden(c)).ToList();

            if (validDonors.Count == 0)
            {
                RenderAltarScene(null, null, "У тебя нет достойных жертв (нужны сигилы).");
                Thread.Sleep(2000);
                return;
            }

            // ВЫБОР ЖЕРТВЫ
            int donorIndex = SelectCardFromDeck(deck, "ВЫБЕРИТЕ ЖЕРТВУ (НИЖНИЙ КАМЕНЬ)", c =>
                c.Abilities.Count > 0 && !IsForbidden(c));

            if (donorIndex == -1) return;
            Card donor = deck[donorIndex];

            RenderAltarScene(null, donor, "Жертва готова.");
            Thread.Sleep(1000);

            // ВЫБОР ПОЛУЧАТЕЛЯ
            // Создаем временный список без донора (визуально), чтобы не выбрать самого себя
            List<Card> recipients = new List<Card>(deck);
            recipients.RemoveAt(donorIndex);

            int recipientIndex = SelectCardFromDeck(recipients, $"КТО ПОЛУЧИТ СИЛУ {donor.Name}? (ВЕРХНИЙ КАМЕНЬ)", c =>
                c.Abilities.Count < 2 && !IsForbidden(c));

            if (recipientIndex == -1) return;
            Card recipient = recipients[recipientIndex];

            RenderAltarScene(recipient, donor, "Ритуал начинается...");
            Thread.Sleep(1000);

            PerformSacrificeAnimation(donor, recipient);
            ApplySacrificeLogic(donor, recipient);
        }

        private static void ApplySacrificeLogic(Card donor, Card recipient)
        {
            // 1. Ищем и удаляем донора (Игнорируя регистр)
            var donorEntry = Game.RunDeck.FirstOrDefault(s => s.Equals(donor.Name, StringComparison.OrdinalIgnoreCase));
            if (donorEntry != null) Game.RunDeck.Remove(donorEntry);

            // 2. Ищем и удаляем получателя (Игнорируя регистр)
            var recipientEntry = Game.RunDeck.FirstOrDefault(s => s.Equals(recipient.Name, StringComparison.OrdinalIgnoreCase));
            if (recipientEntry != null) Game.RunDeck.Remove(recipientEntry);

            // 3. Создаем новую карту
            string newName = recipient.Name + "+";

            List<Ability> newAbilities = new List<Ability>(recipient.Abilities);
            foreach (var ab in donor.Abilities)
            {
                if (!newAbilities.Contains(ab)) newAbilities.Add(ab);
            }

            // Сохраняем редкость оригинальной карты, чтобы легендарка осталась легендаркой
            if (!CardConfig.CardDefinitions.ContainsKey(newName))
            {
                CardConfig.CardDefinitions[newName] = new CardDefinition(
                    recipient.Type, newName, recipient.Attack, recipient.Health,
                    recipient.Cost, recipient.BloodCost, newAbilities, recipient.Tribe, recipient.Rarity
                );
            }
            else
            {
                // Если такая карта уже есть в базе, обновляем её сигилы
                CardConfig.CardDefinitions[newName].Abilities.Clear();
                CardConfig.CardDefinitions[newName].Abilities.AddRange(newAbilities);
            }

            Game.RunDeck.Add(newName);

            Card resultCard = Card.CreateFromName(newName);
            RenderAltarScene(resultCard, null, "РИТУАЛ ЗАВЕРШЕН.");
            Thread.Sleep(2000);
        }

        private static void RenderAltarScene(Card topCard, Card bottomCard, string message)
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            int centerX = Layout.BoardX + 15;

            DrawStones(centerX);

            if (topCard != null)
                CardRenderer.RenderCardRow(new Card[] { topCard }, TOP_CARD_Y, -1, null, centerX);

            if (bottomCard != null)
                CardRenderer.RenderCardRow(new Card[] { bottomCard }, BOTTOM_CARD_Y, -1, null, centerX);

            if (!string.IsNullOrEmpty(message))
            {
                int msgX = Math.Max(0, centerX + 5 - (message.Length / 2));
                Layout.WriteAt(msgX, 42, message, ConsoleColor.Red);
            }

            Graphics.Display();
        }

        private static void DrawStones(int cx)
        {
            int centerAxis = cx + 5;
            ConsoleColor stoneColor = ConsoleColor.Gray;

            // Верхний камень
            int ty = TOP_CARD_Y - 2;
            int tx = cx - 4;
            Layout.WriteAt(tx, ty, @" .─'''''''''''''''─. ", stoneColor);
            Layout.WriteAt(tx, ty + 1, @"/                   \", stoneColor);
            for (int i = 0; i < 10; i++)
            {
                Layout.WriteAt(tx, ty + 2 + i, "│", stoneColor);
                Layout.WriteAt(tx + 20, ty + 2 + i, "│", stoneColor);
            }
            Layout.WriteAt(tx, ty + 12, @"\                   /", stoneColor);
            Layout.WriteAt(tx, ty + 13, @" '─...............─' ", stoneColor);

            // Нижний камень
            int by = BOTTOM_CARD_Y - 2;
            int bx = cx - 8;
            Layout.WriteAt(bx, by, @"     /══════════════════\     ", stoneColor);
            Layout.WriteAt(bx, by + 1, @"    /                    \    ", stoneColor);
            for (int i = 0; i < 10; i++)
            {
                Layout.WriteAt(bx + 4, by + 2 + i, "│", stoneColor);
                Layout.WriteAt(bx + 25, by + 2 + i, "│", stoneColor);
            }
            Layout.WriteAt(bx, by + 12, @"    \                    /    ", stoneColor);
            Layout.WriteAt(bx, by + 13, @"     \══════════════════/     ", stoneColor);

            // Руны и колонны
            Layout.WriteAt(centerAxis - 6, by + 14, "  †   †   †  ", ConsoleColor.DarkRed);
            int[] pillarCenters = { centerAxis - 22, centerAxis + 16 };
            foreach (int px in pillarCenters)
            {
                for (int i = 0; i < 5; i++)
                {
                    int py = 15 + (i * 4);
                    Layout.WriteAt(px, py, @"  ___  ", stoneColor);
                    Layout.WriteAt(px, py + 1, @" |   | ", stoneColor);
                    Layout.WriteAt(px, py + 2, @" |   | ", stoneColor);
                    Layout.WriteAt(px, py + 3, @" |___| ", stoneColor);
                }
            }
        }

        private static void PerformSacrificeAnimation(Card donor, Card recipient)
        {
            int centerX = Layout.BoardX + 15;
            for (int i = 0; i < 15; i++)
            {
                RenderAltarScene(recipient, donor, "ПЕРЕНОС ДУШИ...");
                int particleY = BOTTOM_CARD_Y - 2 - i;
                if (particleY > TOP_CARD_Y + 10)
                {
                    string particle = (i % 2 == 0) ? "  ▲  " : "  |  ";
                    Layout.WriteAt(centerX + 4, particleY, particle, ConsoleColor.Red);
                    Layout.WriteAt(centerX + 1, particleY + 1, ".", ConsoleColor.DarkRed);
                    Layout.WriteAt(centerX + 9, particleY + 1, ".", ConsoleColor.DarkRed);
                }
                Graphics.Display();
                Thread.Sleep(100);
            }
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            Layout.WriteAt(centerX + 4, 20, "!!!", ConsoleColor.White);
            Graphics.Display();
            Thread.Sleep(150);
        }

        private static bool IsForbidden(Card c)
        {
            string n = c.Name.ToUpper();
            return n == "БУЛЫЖНИК" || n == "ПЕНЬ" || n == "ПЛОТИНА" || n == "КОЛОКОЛЬЧИК" || n == "ДЕРЕВО" || n == "ЗАМЕРЗШИЙ ОПОССУМ" || n == "ШКУРА";
        }

        private static List<Card> GetDeckCards()
        {
            List<Card> cards = new List<Card>();
            foreach (var name in Game.RunDeck)
            {
                cards.Add(Card.CreateFromName(name));
            }
            return cards;
        }

        private static int SelectCardFromDeck(List<Card> cards, string prompt, Predicate<Card> filter = null)
        {
            int selection = 0;
            int pageSize = 8;
            while (true)
            {
                int totalPages = (int)Math.Ceiling(cards.Count / (double)pageSize);
                if (totalPages == 0) totalPages = 1;
                int page = selection / pageSize;

                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                Layout.WriteAt(Layout.BoardX, 2, prompt, ConsoleColor.Yellow);

                int startIndex = page * pageSize;
                int endIndex = Math.Min(startIndex + pageSize, cards.Count);

                List<Card> row1 = new List<Card>();
                List<Card> row2 = new List<Card>();
                int localSelection = selection - startIndex;

                for (int i = startIndex; i < endIndex; i++)
                {
                    if (i < startIndex + 4) row1.Add(cards[i]);
                    else row2.Add(cards[i]);
                }

                int sel1 = (localSelection >= 0 && localSelection < 4) ? localSelection : -1;
                CardRenderer.RenderCardRow(row1.ToArray(), 6, sel1, null, Layout.BoardX);

                int sel2 = (localSelection >= 4 && localSelection < 8) ? localSelection - 4 : -1;
                if (row2.Count > 0)
                    CardRenderer.RenderCardRow(row2.ToArray(), 18, sel2, null, Layout.BoardX);

                Layout.WriteAt(Layout.BoardX, 30, $"Страница {page + 1}/{totalPages} | Карта {selection + 1}/{cards.Count}");

                if (selection < cards.Count && filter != null && !filter(cards[selection]))
                    Layout.WriteAt(Layout.BoardX, 32, "ЭТА КАРТА НЕ ПОДХОДИТ", ConsoleColor.Red);
                else
                    Layout.WriteAt(Layout.BoardX, 32, "[ENTER] - ВЫБРАТЬ", ConsoleColor.Green);

                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow) { selection--; if (selection < 0) selection = cards.Count - 1; }
                else if (key == ConsoleKey.RightArrow) { selection++; if (selection >= cards.Count) selection = 0; }
                else if (key == ConsoleKey.DownArrow && selection + 4 < cards.Count) selection += 4;
                else if (key == ConsoleKey.UpArrow && selection - 4 >= 0) selection -= 4;
                else if (key == ConsoleKey.Backspace || key == ConsoleKey.Escape) return -1;
                else if (key == ConsoleKey.Enter)
                {
                    if (selection < cards.Count && (filter == null || filter(cards[selection])))
                        return selection;
                }
            }
        }
    }
}