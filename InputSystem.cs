using System;
using System.Collections.Generic;

namespace alpha_073_011626
{
    public static class InputSystem
    {
        public static int SelectMenuOption(string[] options)
        {
            int index = 0;
            int menuX = Layout.BoardX;

            Console.Clear();

            while (true)
            {
                Graphics.ResetBuffer();

                for (int i = 0; i < options.Length; i++)
                {
                    int y = 5 + (i * 2);
                    if (i == index)
                        Layout.WriteAt(menuX, y, $" {options[i]} ", ConsoleColor.Black, ConsoleColor.White);
                    else
                        Layout.WriteAt(menuX, y, $" {options[i]} ", ConsoleColor.Gray);
                }
                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                {
                    index--;
                    if (index < 0) index = options.Length - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    index++;
                    if (index >= options.Length) index = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return index;
                }
            }
        }

        public static int SelectCardInHand(List<Card> hand, string prompt)
        {
            int index = 0;
            int promptY = 34;
            int handY = 36;

            while (true)
            {
                Graphics.ResetBuffer();

                Game.RenderBattleFrame(BattleSystem.EnemyQueue, BattleSystem.EnemyBoard, BattleSystem.PlayerBoard, -1);
                Layout.WriteAt(Layout.BoardX, promptY, prompt);
                CardRenderer.RenderCardRow(hand.ToArray(), handY, index, null, Layout.BoardX);

                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    index--;
                    if (index < 0) index = hand.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    index++;
                    if (index >= hand.Count) index = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return index;
                }
            }
        }

        public static int SelectBoardSlot(object top, object mid, object bot, string prompt, List<int> markedSlots = null, bool isEnemySelection = false)
        {
            int index = 0;
            Card[] q = (top as Card[]) ?? BattleSystem.EnemyQueue;
            Card[] e = (mid as Card[]) ?? BattleSystem.EnemyBoard;
            Card[] p = (bot as Card[]) ?? BattleSystem.PlayerBoard;

            while (true)
            {
                Graphics.ResetBuffer();

                Game.RenderBattleFrame(q, e, p, -1);

                if (isEnemySelection)
                {
                    CardRenderer.RenderCardRow(e, 12, -1, new List<int> { index }, Layout.BoardX);
                }
                else
                {
                    CardRenderer.RenderCardRow(p, 22, index, markedSlots, Layout.BoardX);
                    // Стрелочка
                    int arrowY = 33;
                    string arrowActive = "     ^      ";
                    int arrowX = Layout.BoardX + (index * 12);
                    Layout.WriteAt(arrowX, arrowY, arrowActive, ConsoleColor.Cyan);
                }

                Layout.WriteAt(Layout.BoardX, 34, prompt);
                CardRenderer.RenderCardRow(Game.PlayerArm.Cards.ToArray(), 36, -1, null, Layout.BoardX);

                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    index--;
                    if (index < 0) index = 3;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    index++;
                    if (index > 3) index = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return index;
                }
                else if (key == ConsoleKey.Backspace || key == ConsoleKey.Escape)
                {
                    return -1;
                }
            }
        }

        // === НОВЫЙ МЕТОД ДЛЯ ТОРГОВЛИ С БОССОМ ===
        // Возвращает кортеж: (row, column). Row 0 = Очередь, Row 1 = Поле врага.
        public static (int row, int col)? SelectEnemyCardForTrade()
        {
            int col = 0;
            int row = 1; // Начинаем с переднего ряда

            while (true)
            {
                Graphics.ResetBuffer();
                Game.RenderBattleFrame(BattleSystem.EnemyQueue, BattleSystem.EnemyBoard, BattleSystem.PlayerBoard, -1);

                // Отрисовка курсора выбора на стороне врага
                // Row 0 (Queue) Y = 2
                // Row 1 (Board) Y = 12
                int renderY = (row == 0) ? 2 : 12;

                // Подсвечиваем выбранную карту рамкой
                Card[] targetArray = (row == 0) ? BattleSystem.EnemyQueue : BattleSystem.EnemyBoard;
                CardRenderer.RenderCardRow(targetArray, renderY, col, null, Layout.BoardX);

                // Доп. индикатор
                int arrowX = Layout.BoardX + (col * 12) + 5;
                Layout.WriteAt(arrowX, renderY - 1, "V", ConsoleColor.Green);

                Layout.WriteAt(Layout.BoardX, 34, "ТОРГОВЛЯ: Выбери карту (СТРЕЛКИ + ENTER)", ConsoleColor.Yellow);
                Layout.WriteAt(Layout.BoardX, 35, "BACKSPACE - Закончить торговлю (если шкур нет)", ConsoleColor.Gray);

                Game.PlayerArm.Render(-1);
                Graphics.Display();

                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.LeftArrow)
                {
                    col--;
                    if (col < 0) col = 3;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    col++;
                    if (col > 3) col = 0;
                }
                else if (key == ConsoleKey.UpArrow)
                {
                    row = 0; // Переход в очередь
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    row = 1; // Переход на доску
                }
                else if (key == ConsoleKey.Enter)
                {
                    return (row, col);
                }
                else if (key == ConsoleKey.Backspace)
                {
                    return null;
                }
            }
        }

        public static int SelectItem()
        {
            int index = 0;
            while (true)
            {
                Graphics.ResetBuffer();

                Game.RenderBattleFrame(BattleSystem.EnemyQueue, BattleSystem.EnemyBoard, BattleSystem.PlayerBoard, -1);
                Game.RenderItems(true, index);

                string itemName = (index < Game.Items.Count) ? ItemData.GetName(Game.Items[index]) : "ПУСТО";
                Layout.WriteAt(Layout.BoardX, 34, $"РЮКЗАК: {itemName} (ENTER - Взять, BACKSPACE - Отмена)");

                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    index--;
                    if (index < 0) index = Game.MaxItems - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    index++;
                    if (index >= Game.MaxItems) index = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    if (index < Game.Items.Count) return index;
                }
                else if (key == ConsoleKey.Backspace || key == ConsoleKey.Escape)
                {
                    return -1;
                }
            }
        }
    }
}