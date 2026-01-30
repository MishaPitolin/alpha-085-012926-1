using System;
using System.Collections.Generic;
using System.Threading;

namespace alpha_073_011626
{
    public static class CaveTrialScreen
    {
        public static void Run()
        {
            // 1. Вступление
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            DrawCreatureEyes(Layout.BoardX + 15);

            Dialog_system.DialogueSystem.PrintDialogue("Ты входишь в темноту...");
            Thread.Sleep(500);
            Dialog_system.DialogueSystem.PrintDialogue("Существо во тьме оценивает твою колоду.");

            // 2. Выбор испытания
            // 0 = Атака (Сила), 1 = Здоровье (Стойкость)
            int trialType = SelectTrialVisual();

            // Сложность испытания (в оригинале зависит от уровня карты, здесь упрощено)
            int targetScore = 5;

            string statName = (trialType == 0) ? "СИЛЫ (Атака)" : "СТОЙКОСТИ (Здоровье)";
            RenderScene(null, $"ИСПЫТАНИЕ {statName}. ЦЕЛЬ: {targetScore}");
            Thread.Sleep(1500);

            // 3. Вытягивание 3 карт
            List<Card> drawnCards = DrawRandomCards(3);

            if (drawnCards.Count == 0)
            {
                RenderScene(null, "У тебя пустая колода. Существо недовольно.");
                Thread.Sleep(2000);
                return;
            }

            // 4. Анимация открытия карт
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            DrawCreatureEyes(Layout.BoardX + 15);
            Layout.WriteAt(Layout.BoardX, 12, $"СУДЬБА ВЫБИРАЕТ... (Цель: {targetScore})", ConsoleColor.Cyan);

            int totalScore = 0;
            int startX = Layout.BoardX;

            for (int i = 0; i < drawnCards.Count; i++)
            {
                // Рисуем карту
                Card c = drawnCards[i];
                CardRenderer.RenderCardRow(new Card[] { c }, 16, -1, null, startX + (i * 12));

                // Звук/Пауза
                Thread.Sleep(600);

                // Добавляем очки
                int val = (trialType == 0) ? c.Attack : c.Health;
                totalScore += val;

                // Визуализация подсчета
                string valStr = (val > 0) ? $"+{val}" : " 0";
                ConsoleColor valColor = (val > 0) ? ConsoleColor.Green : ConsoleColor.Gray;
                Layout.WriteAt(startX + (i * 12) + 4, 28, valStr, valColor);
            }

            // 5. Итог
            Thread.Sleep(500);
            ConsoleColor resultColor = (totalScore >= targetScore) ? ConsoleColor.Green : ConsoleColor.Red;
            Layout.WriteAt(Layout.BoardX, 32, $"ИТОГ: {totalScore} / {targetScore}", resultColor);
            Graphics.Display();
            Thread.Sleep(2000);

            // 6. Награда или провал
            if (totalScore >= targetScore)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Испытание пройдено. Тьма дарует силу.");

                // === ИЗМЕНЕНИЕ: ВЫДАЕМ УЛУЧШЕННУЮ КАРТУ (МУТАЦИЮ) ===
                CardChoiceScreen.RunEnhancedCardReward("ДАР ТЬМЫ: МУТАЦИЯ");
            }
            else
            {
                Dialog_system.DialogueSystem.PrintDialogue("Твои существа слишком слабы... Уходи.");
            }
        }

        private static int SelectTrialVisual()
        {
            int selection = 0;
            string[] options = { "ИСПЫТАНИЕ СИЛЫ (АТАКА)", "ИСПЫТАНИЕ СТОЙКОСТИ (ЖИЗНЬ)" };
            string[] icons = { "⚔", "♥" };

            while (true)
            {
                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                DrawCreatureEyes(Layout.BoardX + 15);

                Layout.WriteAt(Layout.BoardX, 12, "ВЫБЕРИ ИСПЫТАНИЕ:", ConsoleColor.Yellow);

                for (int i = 0; i < options.Length; i++)
                {
                    int y = 16 + (i * 4);
                    string prefix = (i == selection) ? "> " : "  ";
                    ConsoleColor color = (i == selection) ? ConsoleColor.White : ConsoleColor.Gray;

                    Layout.WriteAt(Layout.BoardX, y, $"{prefix}{options[i]}", color);

                    if (i == selection)
                    {
                        // Рисуем большую иконку справа
                        Layout.WriteAt(Layout.BoardX + 35, 17, icons[i], ConsoleColor.Cyan);
                    }
                }

                Layout.WriteAt(Layout.BoardX, 30, "[СТРЕЛКИ] Выбор | [ENTER] Начать", ConsoleColor.White);
                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow || key == ConsoleKey.DownArrow)
                {
                    selection = (selection == 0) ? 1 : 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return selection;
                }
            }
        }

        private static List<Card> DrawRandomCards(int count)
        {
            List<Card> drawn = new List<Card>();

            // Создаем временную копию колоды, чтобы вытягивать без повторений (если в колоде мало карт)
            List<string> tempDeck = new List<string>(Game.RunDeck);
            Random r = new Random();

            for (int i = 0; i < count; i++)
            {
                if (tempDeck.Count == 0) break;

                int index = r.Next(tempDeck.Count);
                string name = tempDeck[index];

                drawn.Add(Card.CreateFromName(name));
                tempDeck.RemoveAt(index);
            }

            return drawn;
        }

        private static void RenderScene(List<Card> cards, string message)
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            DrawCreatureEyes(Layout.BoardX + 15);

            if (cards != null)
            {
                CardRenderer.RenderCardRow(cards.ToArray(), 16, -1, null, Layout.BoardX);
            }

            if (!string.IsNullOrEmpty(message))
            {
                Layout.WriteAt(Layout.BoardX, 35, message, ConsoleColor.Yellow);
            }
            Graphics.Display();
        }

        private static void DrawCreatureEyes(int x)
        {
            // Рисуем глаза в темноте
            ConsoleColor c = ConsoleColor.Yellow;

            // Левый глаз
            Layout.WriteAt(x, 6, @"   ___   ", ConsoleColor.White);
            Layout.WriteAt(x, 7, @"  /   \  ", ConsoleColor.White);
            Layout.WriteAt(x + 2, 7, @"(o)", c);

            // Правый глаз
            Layout.WriteAt(x + 12, 6, @"   ___   ", ConsoleColor.White);
            Layout.WriteAt(x + 12, 7, @"  /   \  ", ConsoleColor.White);
            Layout.WriteAt(x + 14, 7, @"(o)", c);

            // Зубы (еле видны)
            Layout.WriteAt(x + 4, 10, @"v v v v v", ConsoleColor.White);
        }
    }
}