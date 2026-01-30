using System;
using System.Collections.Generic;
using System.Linq; // Обязательно для работы FirstOrDefault
using System.Threading;

namespace alpha_073_011626
{
    public static class BoneLordScreen
    {
        public static void Run()
        {
            // 1. Проверка: Есть ли уже дар?
            if (Game.HasBoneLordBoon)
            {
                RenderScene("ТЫ УЖЕ ПОЛУЧИЛ МОЙ ДАР. УХОДИ.", null);
                Thread.Sleep(2000);
                return;
            }

            // 2. Вступление
            RenderScene("ПРИНЕСИ МНЕ ЖЕРТВУ.", null);
            Thread.Sleep(1500);
            RenderScene("ОДНА ЖИЗНЬ РАДИ ВЕЧНОСТИ.", null);
            Thread.Sleep(1500);

            // 3. Получаем список карт для жертвы
            List<Card> deck = GetDeckCards();
            if (deck.Count == 0)
            {
                RenderScene("У ТЕБЯ НЕТ ДОСТОЙНЫХ ЖЕРТВ.", null);
                Thread.Sleep(2000);
                return;
            }

            // 4. Выбор жертвы
            int selection = SelectVictim(deck);
            if (selection == -1) return;

            Card victim = deck[selection];

            // 5. Анимация жертвоприношения
            RenderScene($"ПРОЩАЙ, {victim.Name.ToUpper()}...", victim);
            Thread.Sleep(1000);

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            DrawSkull(Layout.BoardX + 15, true); // Череп с красными глазами
            Layout.WriteAt(Layout.BoardX + 10, 20, "*ХРУСТ КОСТЕЙ*", ConsoleColor.Red);
            Graphics.Display();
            Thread.Sleep(1500);

            // 6. Удаление карты (Исправлено: не зависит от регистра)
            string cardToRemove = Game.RunDeck.FirstOrDefault(x => x.Equals(victim.Name, StringComparison.OrdinalIgnoreCase));
            if (cardToRemove != null)
            {
                Game.RunDeck.Remove(cardToRemove);
            }

            // 7. Выдача дара
            Game.HasBoneLordBoon = true;

            RenderScene("ПРИМИ МОЙ ДАР. (Начинаешь бой с 1 костью).", null);
            Thread.Sleep(2500);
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

        private static int SelectVictim(List<Card> cards)
        {
            int selection = 0;
            while (true)
            {
                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                DrawSkull(Layout.BoardX + 15, false);

                Layout.WriteAt(Layout.BoardX, 12, "ВЫБЕРИТЕ КАРТУ ДЛЯ ЖЕРТВЫ:", ConsoleColor.Red);

                int centerX = Layout.BoardX + 15;
                Card current = cards[selection];

                // Рендер карты
                CardRenderer.RenderCardRow(new Card[] { current }, 16, 0, null, centerX);

                // Навигация
                Layout.WriteAt(centerX - 10, 30, $"< {selection + 1} / {cards.Count} >", ConsoleColor.Gray);
                Layout.WriteAt(centerX - 15, 32, "[СТРЕЛКИ] Листать | [ENTER] Принести в жертву", ConsoleColor.White);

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
                else if (key == ConsoleKey.Enter)
                {
                    return selection;
                }
                else if (key == ConsoleKey.Backspace || key == ConsoleKey.Escape)
                {
                    return -1;
                }
            }
        }

        private static void RenderScene(string text, Card card)
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            DrawSkull(Layout.BoardX + 15, false);

            if (card != null)
            {
                CardRenderer.RenderCardRow(new Card[] { card }, 16, 0, null, Layout.BoardX + 15);
            }

            if (!string.IsNullOrEmpty(text))
            {
                int txtX = Math.Max(0, (Graphics.Width / 2) - (text.Length / 2));
                Layout.WriteAt(txtX, 35, text, ConsoleColor.Red);
            }
            Graphics.Display();
        }

        private static void DrawSkull(int x, bool active)
        {
            ConsoleColor boneColor = ConsoleColor.Gray;
            ConsoleColor eyeColor = active ? ConsoleColor.Red : ConsoleColor.Black;

            Layout.WriteAt(x, 4, @"      _______      ", boneColor);
            Layout.WriteAt(x, 5, @"    /         \    ", boneColor);
            Layout.WriteAt(x, 6, @"   /  _     _  \   ", boneColor);

            // Глаза
            Layout.WriteAt(x, 7, @"  |  ", boneColor);
            Layout.WriteAt(x + 5, 7, "( )", eyeColor);
            Layout.WriteAt(x + 10, 7, "   ", boneColor);
            Layout.WriteAt(x + 13, 7, "( )", eyeColor);
            Layout.WriteAt(x + 16, 7, "  |  ", boneColor);

            Layout.WriteAt(x, 8, @"   \     ^     /   ", boneColor);
            Layout.WriteAt(x, 9, @"    \  |||||  /    ", boneColor);
            Layout.WriteAt(x, 10, @"     \_______/     ", boneColor);
        }
    }
}