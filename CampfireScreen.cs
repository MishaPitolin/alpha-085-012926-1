using System;
using System.Collections.Generic;
using System.Linq; // Обязательно для FirstOrDefault
using System.Threading;

namespace alpha_073_011626
{
    public static class CampfireScreen
    {
        private const int CARD_Y = 22; // Высота отрисовки карты
        private static Random rng = new Random();

        public static void Run()
        {
            // 1. ОПРЕДЕЛЯЕМ ТИП КОСТРА (Рандомно)
            bool isAttackBuff = rng.Next(0, 2) == 0;
            string buffName = isAttackBuff ? "СИЛА (+1 Атака)" : "ЗДОРОВЬЕ (+2 Жизни)";

            RenderScene(null, "Выжившие окружают костер...", ConsoleColor.DarkYellow);
            Thread.Sleep(1500);

            RenderScene(null, $"Этот огонь дарует {buffName}", ConsoleColor.Yellow);
            Thread.Sleep(1500);

            // 2. ВЫБОР КАРТЫ
            List<Card> deck = GetDeckCards();
            var validCards = deck.Where(c => !IsForbidden(c)).ToList();

            if (validCards.Count == 0)
            {
                RenderScene(null, "У тебя нет карт, которые могут согреться.", ConsoleColor.Gray);
                Thread.Sleep(2000);
                return;
            }

            int selectedIndex = SelectCardFromDeck(deck, $"ВЫБЕРИ КАРТУ ДЛЯ {buffName}", c => !IsForbidden(c));
            if (selectedIndex == -1) return;

            Card selectedCard = deck[selectedIndex];

            // 3. АНИМАЦИЯ
            RenderScene(selectedCard, $"{selectedCard.Name} приближается к огню...", ConsoleColor.White);
            Thread.Sleep(1000);

            for (int i = 0; i < 3; i++)
            {
                RenderScene(selectedCard, "Пламя разгорается...", ConsoleColor.Red, true);
                Thread.Sleep(400);
                RenderScene(selectedCard, "ПЛАМЯ РАЗГОРАЕТСЯ...", ConsoleColor.DarkRed, true);
                Thread.Sleep(400);
            }

            // 4. ПРИМЕНЕНИЕ ЭФФЕКТА
            ApplyBuff(selectedCard, isAttackBuff);

            // Финал
            Card updatedCard = Card.CreateFromName(Game.RunDeck.Last());
            RenderScene(updatedCard, "Сила получена.", ConsoleColor.Green);
            Thread.Sleep(2000);
        }

        private static void ApplyBuff(Card card, bool isAttack)
        {
            // Удаляем старую версию (Игнорируя регистр)
            string cardInDeck = Game.RunDeck.FirstOrDefault(
                s => s.Equals(card.Name, StringComparison.OrdinalIgnoreCase)
            );
            if (cardInDeck != null)
            {
                Game.RunDeck.Remove(cardInDeck);
            }

            // Вычисляем новые статы
            int newAtk = card.Attack + (isAttack ? 1 : 0);
            int newHp = card.Health + (isAttack ? 0 : 2);

            // Имя для модифицированной карты
            string newName = card.Name + (isAttack ? "⚔" : "♥");

            // Регистрируем/Обновляем определение карты
            if (!CardConfig.CardDefinitions.ContainsKey(newName))
            {
                CardConfig.CardDefinitions[newName] = new CardDefinition(
                    card.Type,
                    newName,
                    newAtk,
                    newHp,
                    card.Cost,
                    card.BloodCost,
                    new List<Ability>(card.Abilities),
                    card.Tribe,
                    card.Rarity // <--- СОХРАНЕНИЕ РЕДКОСТИ
                );
            }

            Game.RunDeck.Add(newName);
        }

        // === ОТРИСОВКА СЦЕНЫ ===
        private static void RenderScene(Card cardOnFire, string message, ConsoleColor msgColor, bool flicker = false)
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            int centerX = Layout.BoardX + 15;

            DrawFence(centerX);
            DrawSurvivors(centerX, flicker);
            DrawFire(centerX, flicker);

            if (cardOnFire != null)
            {
                CardRenderer.RenderCardRow(new Card[] { cardOnFire }, CARD_Y, -1, null, centerX);
            }
            else
            {
                DrawCampfireIcon(centerX, CARD_Y + 2);
            }

            Layout.WriteAt(Layout.BoardX, 38, message, msgColor);
            Graphics.Display();
        }

        private static void DrawFence(int cx)
        {
            ConsoleColor fenceColor = ConsoleColor.DarkRed;
            string spike = "Λ";
            string post = "║";

            for (int i = -30; i <= 30; i += 4)
            {
                int yOffset = Math.Abs(i) / 6;
                int x = cx + i;
                int y = 5 + yOffset;
                Layout.WriteAt(x, y, spike, fenceColor);
                for (int h = 0; h < 10; h++)
                {
                    Layout.WriteAt(x, y + 1 + h, post, fenceColor);
                }
            }
        }

        private static void DrawSurvivors(int cx, bool flicker)
        {
            ConsoleColor skinColor = ConsoleColor.DarkYellow;
            int[] pos = { -22, -12, 0, 12, 22 };
            int yBase = 12;

            for (int i = 0; i < pos.Length; i++)
            {
                int x = cx + pos[i];
                int y = yBase + (Math.Abs(pos[i]) / 5);
                Layout.WriteAt(x - 2, y, @" .--. ", skinColor);
                Layout.WriteAt(x - 2, y + 1, @"( oo )", skinColor);
                Layout.WriteAt(x - 2, y + 2, @" \__/ ", skinColor);
                Layout.WriteAt(x - 3, y + 3, @"  /||\", skinColor);
                Layout.WriteAt(x - 3, y + 4, @"   || ", skinColor);
                Layout.WriteAt(x - 3, y + 5, @"  /  \", skinColor);
            }
        }

        private static void DrawFire(int cx, bool flicker)
        {
            int y = CARD_Y + 10;
            ConsoleColor c1 = flicker ? ConsoleColor.Red : ConsoleColor.Yellow;
            ConsoleColor c2 = flicker ? ConsoleColor.DarkRed : ConsoleColor.Red;

            Layout.WriteAt(cx - 5, y, @"'     '    ", c1);
            Layout.WriteAt(cx - 5, y + 1, @"   '    '  ", c1);
            Layout.WriteAt(cx - 5, y + 2, @"'  /\      ", c2);
            Layout.WriteAt(cx - 6, y + 3, @"/________\ ", ConsoleColor.White);
            Layout.WriteAt(cx - 7, y + 4, @"(__________)", ConsoleColor.White);
        }

        private static void DrawCampfireIcon(int x, int y)
        {
            Layout.WriteAt(x + 2, y, @"  /\  ", ConsoleColor.Yellow);
            Layout.WriteAt(x + 2, y + 1, " (  ) ", ConsoleColor.Yellow);
            Layout.WriteAt(x + 2, y + 2, " (__) ", ConsoleColor.Red);
            Layout.WriteAt(x + 2, y + 4, "+ БОНУС", ConsoleColor.White);
        }

        private static bool IsForbidden(Card c)
        {
            string n = c.Name.ToUpper();
            return n == "БУЛЫЖНИК"
                || n == "ПЕНЬ"
                || n == "ПЛОТИНА"
                || n == "ШКУРА"
                || n == "ЗАМЕРЗШИЙ ОПОССУМ";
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

        private static int SelectCardFromDeck(List<Card> cards, string prompt, Predicate<Card> filter)
        {
            int selection = 0;
            int pageSize = 8;

            while (true)
            {
                int page = selection / pageSize;
                int startIndex = page * pageSize;
                int endIndex = Math.Min(startIndex + pageSize, cards.Count);
                int totalPages = (int)Math.Ceiling(cards.Count / (double)pageSize);

                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                Layout.WriteAt(Layout.BoardX, 2, prompt, ConsoleColor.Yellow);

                List<Card> row1 = new List<Card>();
                List<Card> row2 = new List<Card>();
                int localSelection = selection - startIndex;

                for (int i = startIndex; i < endIndex; i++)
                {
                    if (i < startIndex + 4)
                        row1.Add(cards[i]);
                    else
                        row2.Add(cards[i]);
                }

                int sel1 = (localSelection >= 0 && localSelection < 4) ? localSelection : -1;
                CardRenderer.RenderCardRow(row1.ToArray(), 6, sel1, null, Layout.BoardX);

                int sel2 = (localSelection >= 4 && localSelection < 8) ? localSelection - 4 : -1;
                if (row2.Count > 0)
                    CardRenderer.RenderCardRow(row2.ToArray(), 18, sel2, null, Layout.BoardX);

                Layout.WriteAt(Layout.BoardX, 30, $"Страница {page + 1}/{totalPages} | Карта {selection + 1}/{cards.Count}");

                if (selection < cards.Count && !filter(cards[selection]))
                    Layout.WriteAt(Layout.BoardX, 32, "НЕЛЬЗЯ СОГРЕТЬ ЭТО", ConsoleColor.Red);
                else
                    Layout.WriteAt(Layout.BoardX, 32, "[ENTER] - БРОСИТЬ В КОСТЕР", ConsoleColor.Green);

                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    selection--;
                    if (selection < 0) selection = cards.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    selection++;
                    if (selection >= cards.Count) selection = 0;
                }
                else if (key == ConsoleKey.DownArrow && selection + 4 < cards.Count)
                {
                    selection += 4;
                }
                else if (key == ConsoleKey.UpArrow && selection - 4 >= 0)
                {
                    selection -= 4;
                }
                else if (key == ConsoleKey.Backspace)
                {
                    return -1;
                }
                else if (key == ConsoleKey.Enter)
                {
                    if (selection < cards.Count && filter(cards[selection]))
                        return selection;
                }
            }
        }
    }
}