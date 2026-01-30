using System;
using System.Collections.Generic;
using System.Threading;

namespace alpha_073_011626
{
    public static class ItemSelectionScreen
    {
        // Арт рюкзака
        private static readonly string[] BackpackArt = new string[]
        {
            @"        ⢀⣀⣀⣀⣀⣀⣀⣀⣀⡀        ",
            @"        ⠘⠉⠉⠉⠉⠉⠉⠉⠉⠃        ",
            @"   ⣾⠀⣿⣿⡿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⢿⣿⣿⠀⢷   ",
            @"  ⢰⡏⠀⣿⣿⠀⣴⣶⣶⣶⣶⣶⣶⣶⣶⣦⠀⣿⣿⡀⢸⡆  ",
            @"  ⢸⡇⠀⣿⣿⣆⠘⠻⠇⢠⣤⣤⡄⠸⠟⠋⣠⣿⣿⡇⢸⡇  ",
            @"  ⢸⣇⠀⣿⣿⣿⣿⣶⣆⣈⣉⣉⣁⣰⣶⣿⣿⣿⣿⠃⢸⡇  ",
            @"  ⠈⣿⣀⣉⣉⠉⠛⠛⠛⠛⠛⠛⠛⠛⠛⠛⠉⣉⣉⣀⣿   ",
            @"⢀⡴⠀⣉⣉⠉⠉⠉⠛⠛⠛⠛⠛⠛⠛⠛⠛⠛⠉⠉⠉⣉⣉⠀⢦⡀",
            @"⠈⣀⠀⣿⣿⠀⣿⣿⠀⠛⠛⠉⠉⠉⠉⠛⠛⠀⣿⣿⠀⣿⣿⠀⣀⠁",
            @"⢸⡇⢀⣿⣿⠀⣿⣿⠀⣿⣿⣿⣿⣿⣿⣿⣿⠀⣿⣿⠀⣿⣿⡀⢸⡇",
            @"⢸⡇⢸⣿⠀⣤⡤⢤⣄⠘⠻⠿⠿⠿⠿⠟⠃⣠⡤⢤⣤⠀⣿⡇⢸⡇",
            @"⢠⡄⢸⣿⠀⠛⠃⠘⠋⢸⣶⣶⣆⣰⣶⣶⡇⠙⠃⠘⠛⠀⣿⡇⢠⡄",
            @"⢠⡄⠸⣿⣿⠀⠷⠞⠀⠛⠛⠿⠿⠿⠿⠛⠛⠀⠳⠾⠀⣿⣿⠇⢠⡄",
            @"⠘⠗⠀⣿⣿⠀⣶⣶⠀⣿⣷⣶⣶⣶⣶⣾⣿⠀⣶⣶⠀⣿⣿⠀⠺⠃",
            @"   ⠉⠉⠀⠉⠉⠀⠉⠉⠉⠉⠉⠉⠉⠉⠀⠉⠉⠀⠉⠉   "
        };

        public static void Run()
        {
            // === СПЕЦИАЛЬНЫЙ СЦЕНАРИЙ ДЛЯ ОБУЧЕНИЯ (ПЕРВЫЙ РАЗ) ===
            if (Game.IsTutorial && !Game.IsEndlessRun && Game.Items.Count == 0)
            {
                RunTutorialSequence();
                return;
            }
            // =======================================================

            // Если рюкзак уже полон (обычная логика)
            if (Game.Items.Count >= Game.MaxItems)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Твой рюкзак полон. Ты не можешь нести больше.");
                Thread.Sleep(500);
                Dialog_system.DialogueSystem.PrintDialogue("Но эта тварь может что-то найти...");

                // Выдача карты "Крыса"
                Game.RunDeck.Add("крыса");

                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                Card крыса = Card.CreateFromName("крыса");
                Layout.WriteAt(Layout.BoardX, 10, "ПОЛУЧЕНА КАРТА:", ConsoleColor.Green);
                CardRenderer.RenderCardRow(new Card[] { крыса }, 14, 0, null, Layout.BoardX);
                Graphics.Display();
                Thread.Sleep(2000);

                return;
            }

            Dialog_system.DialogueSystem.PrintDialogue("Выбери предметы, чтобы наполнить рюкзак.");

            // Цикл пока есть место
            while (Game.Items.Count < Game.MaxItems)
            {
                ItemType[] options = GenerateOptions();
                ItemType picked = ChooseItem(options);
                Game.AddItem(picked);

                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                Graphics.Display();
                Dialog_system.DialogueSystem.PrintDialogue($"Ты взял {ItemData.GetName(picked)}.");
            }

            Dialog_system.DialogueSystem.PrintDialogue("Теперь ты готов идти дальше.");
        }

        // === СКРИПТ ОБУЧЕНИЯ: ВЫДАЧА ПРЕДМЕТОВ БЕЗ ВЫБОРА ===
        private static void RunTutorialSequence()
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // 1. Вступление
            RenderBackpackOnly();
            Dialog_system.DialogueSystem.PrintDialogue("Тебе понадобятся инструменты для выживания.");

            // 2. Выдача Клещей
            ShowItemPresentation(ItemType.Pliers);
            Game.AddItem(ItemType.Pliers);
            Dialog_system.DialogueSystem.PrintDialogue("Клещи. Вырви зуб... Положи его на чашу весов.");
            Dialog_system.DialogueSystem.PrintDialogue("Боль временна. Победа вечна.");

            // 3. Выдача Белки в бутылке
            ShowItemPresentation(ItemType.SquirrelBottle);
            Game.AddItem(ItemType.SquirrelBottle);
            Dialog_system.DialogueSystem.PrintDialogue("Белка в бутылке. Разбей в случае крайней нужды.");
            Dialog_system.DialogueSystem.PrintDialogue("Кровь всегда пригодится.");

            // 4. Выдача Второй белки
            ShowItemPresentation(ItemType.SquirrelBottle);
            Game.AddItem(ItemType.SquirrelBottle);
            Dialog_system.DialogueSystem.PrintDialogue("И еще одна. На всякий случай.");

            // 5. Финал
            RenderSelectionScreen(new ItemType[3], -1); // Показываем полный инвентарь
            Dialog_system.DialogueSystem.PrintDialogue("Твой рюкзак полон. Используй их мудро.");
        }

        // Отрисовка одного предмета по центру для презентации
        private static void ShowItemPresentation(ItemType item)
        {
            Graphics.ClearArea(0, 10, Graphics.Width, 25);
            RenderBackpackOnly();

            // Рисуем предмет по центру
            int centerX = Layout.BoardX + 18;
            int centerY = 16;
            string[] art = ItemData.Art[item];
            string name = ItemData.GetName(item);

            Layout.WriteAt(centerX - 4, centerY - 2, "ПОЛУЧЕНО:", ConsoleColor.Yellow);

            for (int i = 0; i < art.Length; i++)
            {
                Layout.WriteAt(centerX, centerY + i, art[i], ConsoleColor.Cyan);
            }
            Layout.WriteAt(centerX - 1, centerY + 5, name, ConsoleColor.Cyan);

            // Отрисовка текущего состояния инвентаря справа
            Game.RenderItems(false, -1);
            Graphics.Display();
        }

        private static void RenderBackpackOnly()
        {
            int backpackX = Layout.LeftZoneX + 2;
            int backpackY = 12;
            for (int i = 0; i < BackpackArt.Length; i++)
            {
                Layout.WriteAt(backpackX, backpackY + i, BackpackArt[i], ConsoleColor.Gray);
            }
        }
        // ========================================================

        private static ItemType ChooseItem(ItemType[] options)
        {
            int selection = 1;
            bool chosen = false;

            while (!chosen)
            {
                RenderSelectionScreen(options, selection);
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    selection--;
                    if (selection < 0) selection = 2;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    selection++;
                    if (selection > 2) selection = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    chosen = true;
                }
            }
            return options[selection];
        }

        private static void RenderSelectionScreen(ItemType[] options, int selectedIndex)
        {
            Graphics.ClearArea(0, 10, Graphics.Width, 25);
            RenderBackpackOnly();

            string title = $"ВЫБЕРИ ПРЕДМЕТ ({Game.Items.Count}/{Game.MaxItems})";
            if (selectedIndex == -1) title = "РЮКЗАК ПОЛОН";
            Layout.WriteAt(Layout.BoardX + 15, 12, title, ConsoleColor.Yellow);

            if (options != null && options.Length == 3 && options[0] != ItemType.None)
            {
                int startX = Layout.BoardX + 2;
                int startY = 16;
                int gap = 16;

                for (int i = 0; i < 3; i++)
                {
                    int itemX = startX + (i * gap);
                    ItemType item = options[i];
                    string[] art = ItemData.Art[item];
                    ConsoleColor color = (i == selectedIndex) ? ConsoleColor.Cyan : ConsoleColor.Gray;

                    if (i == selectedIndex)
                    {
                        Layout.WriteAt(itemX + 2, startY - 2, " | ", ConsoleColor.Cyan);
                        Layout.WriteAt(itemX + 2, startY - 1, " V ", ConsoleColor.Cyan);
                    }

                    for (int r = 0; r < art.Length; r++)
                    {
                        Layout.WriteAt(itemX, startY + r, art[r], color);
                    }

                    if (i == selectedIndex)
                    {
                        Layout.WriteAt(itemX - 1, startY + 5, ItemData.GetName(item), ConsoleColor.Cyan);
                    }
                }
            }

            Game.RenderItems(false, -1);
            Graphics.Display();
        }

        private static ItemType[] GenerateOptions()
        {
            Random rnd = new Random();
            ItemType[] opts = new ItemType[3];
            List<ItemType> pool = new List<ItemType>
            {
                ItemType.SquirrelBottle,
                ItemType.Pliers,
                ItemType.Scissors,
                ItemType.HoggyBank,
                ItemType.Fan,
                ItemType.FrozenOpossum,
                ItemType.BlackGoat,
                ItemType.Boulder,
            };

            for (int i = 0; i < 3; i++)
            {
                opts[i] = pool[rnd.Next(pool.Count)];
            }
            return opts;
        }
    }
}