using System;
using System.Collections.Generic;
using System.Threading;

namespace alpha_073_011626
{
    public static class TrapperShopScreen
    {
        public static void Run()
        {
            // Установка лица
            Dialog_system.CurrentFace = FaceType.Trapper;

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            int centerX = Layout.BoardX;

            Dialog_system.DrawFace(FaceType.Trapper);
            // Очищаем область текста, чтобы он не накладывался на лицо
            Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

            Dialog_system.DialogueSystem.PrintDialogue("Зубы... Я чую зубы.");
            Thread.Sleep(500);
            Dialog_system.DialogueSystem.PrintDialogue($"У тебя {Game.Teeth} зубов. Выбирай шкуры.");

            List<Card> wares = new List<Card>
            {
                Card.CreateFromName("шкура кролика"),
                Card.CreateFromName("шкура волка"),
                Card.CreateFromName("золотая шкура")
            };

            int[] prices = { 2, 5, 8 };
            int selection = 0;
            bool shopping = true;

            while (shopping)
            {
                Graphics.ResetBuffer();

                // 1. Рисуем лицо Охотника на фоне
                Dialog_system.DrawFace(FaceType.Trapper);

                // 2. ВАЖНО: Стираем нижнюю часть лица, создавая "стол" для товаров
                Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

                string teethInfo = $"ЗУБЫ: {Game.Teeth}";
                Layout.WriteAt(centerX - (teethInfo.Length / 2), 13, teethInfo, ConsoleColor.Yellow);

                int cardY = 17;
                int gap = 16;
                int totalWidth = ((wares.Count - 1) * gap) + 12;
                int startX = (Graphics.Width / 2) - (totalWidth / 2);

                for (int i = 0; i < wares.Count; i++)
                {
                    int cardX = startX + (i * gap);
                    int selIndex = (i == selection) ? 0 : -1;

                    // Рисуем карты
                    CardRenderer.RenderCardRow(new Card[] { wares[i] }, cardY, selIndex, null, cardX);

                    string priceText = $"{prices[i]} ЗУБОВ";
                    ConsoleColor priceColor = (Game.Teeth >= prices[i]) ? ConsoleColor.Green : ConsoleColor.Red;
                    Layout.WriteAt(cardX, cardY + 11, priceText, priceColor);

                    if (i == selection)
                        Layout.WriteAt(cardX + 5, cardY - 2, "▼", ConsoleColor.Cyan);
                }

                Layout.WriteAt(centerX - 25, 38, "[СТРЕЛКИ] Выбор | [ENTER] Купить | [BACKSPACE] Уйти", ConsoleColor.Gray);
                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    selection--;
                    if (selection < 0) selection = wares.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    selection++;
                    if (selection >= wares.Count) selection = 0;
                }
                else if (key == ConsoleKey.Backspace || key == ConsoleKey.Escape)
                {
                    shopping = false;
                }
                else if (key == ConsoleKey.Enter)
                {
                    int cost = prices[selection];
                    if (Game.Teeth >= cost)
                    {
                        Game.Teeth -= cost;
                        Game.RunDeck.Add(wares[selection].Name);

                        // Очищаем область для сообщения о покупке
                        Graphics.ClearArea(0, 12, Graphics.Width, 30);
                        Layout.WriteAt(centerX - 10, 20, "КУПЛЕНО!", ConsoleColor.Green);
                        Graphics.Display();
                        Thread.Sleep(600);
                    }
                    else
                    {
                        Graphics.ClearArea(0, 12, Graphics.Width, 30);
                        Layout.WriteAt(centerX - 10, 20, "НЕ ХВАТАЕТ ЗУБОВ!", ConsoleColor.Red);
                        Graphics.Display();
                        Thread.Sleep(600);
                    }
                }
            }
            Dialog_system.DialogueSystem.PrintDialogue("Удачной охоты...");
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // Возврат лица
            Dialog_system.CurrentFace = FaceType.Leshy;
        }
    }
}