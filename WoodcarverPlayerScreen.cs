using alpha_073_011626;
using System;
using System.Collections.Generic;
using System.Threading;

namespace alpha_073_011626
{
    public static class WoodcarverPlayerScreen
    {
        private class CarverOption
        {
            public Tribe Tribe;
            public Ability Ability;
            public bool IsHead => Tribe != Tribe.None;

            public CarverOption(Tribe tribe, Ability ability)
            {
                Tribe = tribe;
                Ability = ability;
            }
        }

        public static void Run()
        {
            // Установка лица
            Dialog_system.CurrentFace = FaceType.Woodcarver;

            List<CarverOption> options = new List<CarverOption>();
            Random r = new Random();

            for (int i = 0; i < 3; i++)
            {
                if (r.Next(2) == 0) // Голова
                {
                    Tribe t = (Tribe)r.Next(1, 6);
                    options.Add(new CarverOption(t, Ability.None));
                }
                else // Тело
                {
                    Ability[] abilities = {
                        Ability.Airborne, Ability.Deathtouch, Ability.AntBased,
                        Ability.Hoarder, Ability.Unkillable, Ability.SharpQuills,
                        Ability.BifurcatedStrike, Ability.Sprinter, Ability.MightyLeap,
                    };
                    Ability a = abilities[r.Next(abilities.Length)];
                    options.Add(new CarverOption(Tribe.None, a));
                }
            }

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // Рисуем лицо один раз для вступления
            Dialog_system.DrawFace(FaceType.Woodcarver);
            Graphics.ClearArea(0, 30, Graphics.Width, 10); // Чистим место под текст

            Dialog_system.DialogueSystem.PrintDialogue("Резчица кивает тебе. 'Выбери одну деталь'.");

            CarverOption selected = SelectOptionVisual(options);

            if (selected.IsHead)
            {
                Game.PlayerTotemTribe = selected.Tribe;
                ShowConfirmation(selected);
                Dialog_system.DialogueSystem.PrintDialogue($"Ты берешь голову {GetTribeNameRU(selected.Tribe)}.");
            }
            else
            {
                Game.PlayerTotemAbility = selected.Ability;
                ShowConfirmation(selected);
                Dialog_system.DialogueSystem.PrintDialogue($"Ты берешь тело с символом {GetAbilityNameRU(selected.Ability)}.");
            }

            if (Game.PlayerTotemTribe != Tribe.None && Game.PlayerTotemAbility != Ability.None)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Твой тотем готов! Он поможет в бою.");
            }

            // Возврат
            Dialog_system.CurrentFace = FaceType.Leshy;
        }

        private static void ShowConfirmation(CarverOption opt)
        {
            Graphics.ResetBuffer();
            Dialog_system.DrawFace(FaceType.Woodcarver);
            Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

            int centerX = Layout.BoardX + 15;
            DrawTotemPiece(centerX, 16, opt, true, true);
            Graphics.Display();
        }

        private static CarverOption SelectOptionVisual(List<CarverOption> options)
        {
            int selection = 0;

            while (true)
            {
                Graphics.ResetBuffer();

                // 1. Рисуем лицо на заднем плане
                Dialog_system.DrawFace(FaceType.Woodcarver);

                // 2. Очищаем зону "стола" (все что ниже глаз)
                // Это создает эффект, что резчица смотрит из-за стола
                Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

                int centerX = Layout.BoardX;

                // ИСПРАВЛЕНИЕ: Текст теперь выводится на "столе" (Y=13), а не поверх носа (Y=5)
                Layout.WriteAt(centerX, 13, "РЕЗЧИЦА ПРЕДЛАГАЕТ:", ConsoleColor.Cyan, ConsoleColor.Black);

                int gap = 20;
                int totalWidth = (options.Count - 1) * gap;
                int startX = (Graphics.Width / 2) - (totalWidth / 2);
                int startY = 17; // Чуть ниже, чтобы не наезжать на заголовок

                for (int i = 0; i < options.Count; i++)
                {
                    int x = startX + (i * gap);
                    bool isSelected = (i == selection);
                    DrawTotemPiece(x, startY, options[i], isSelected, true);

                    if (isSelected)
                    {
                        Layout.WriteAt(x, startY - 2, "▼", ConsoleColor.Cyan);
                        string type = options[i].IsHead ? "ГОЛОВА" : "ТЕЛО";
                        string value = options[i].IsHead ?
                            GetTribeNameRU(options[i].Tribe) :
                            GetAbilityNameRU(options[i].Ability);

                        string fullName = $"{type}: {value}";
                        int textX = Math.Max(0, x - (fullName.Length / 2));
                        Layout.WriteAt(textX, startY + 8, fullName, ConsoleColor.White);

                        if (!options[i].IsHead)
                        {
                            string desc = AbilityDescriber.GetDescription(options[i].Ability, "").Replace(".", "").Trim();
                            if (desc.Contains("-")) desc = desc.Substring(desc.IndexOf('-') + 1).Trim();
                            int descX = Math.Max(0, centerX + 6 - (desc.Length / 2));
                            Layout.WriteAt(descX, startY + 12, desc, ConsoleColor.Gray);
                        }
                    }
                }

                Layout.WriteAt(centerX - 12, 38, "[СТРЕЛКИ] Выбор | [ENTER] Взять", ConsoleColor.Gray);
                Graphics.Display();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow) { selection--; if (selection < 0) selection = options.Count - 1; }
                else if (key == ConsoleKey.RightArrow) { selection++; if (selection >= options.Count) selection = 0; }
                else if (key == ConsoleKey.Enter) return options[selection];
            }
        }

        private static void DrawTotemPiece(int cx, int y, CarverOption opt, bool selected, bool centered)
        {
            ConsoleColor woodColor = selected ? ConsoleColor.Yellow : ConsoleColor.Gray;
            ConsoleColor detailColor = selected ? ConsoleColor.Cyan : ConsoleColor.Gray;

            if (opt.IsHead)
            {
                string[] headArt = GetHeadArt(opt.Tribe);
                for (int i = 0; i < headArt.Length; i++)
                {
                    string line = headArt[i];
                    Layout.WriteAt(cx - (line.Length / 2), y + i, line, woodColor);
                }
                Layout.WriteAt(cx - 3, y + 4, @" \___/ ", woodColor);
            }
            else
            {
                // ИСПРАВЛЕНИЕ: Ровная отрисовка тела тотема
                // Коробка шириной 7 символов (включая рамки)

                // Верхняя грань
                Layout.WriteAt(cx - 3, y, "┌─────┐", woodColor);

                // Середина (Стенки и иконка)
                string icon = AbilityInfo.GetIcon(opt.Ability);

                // Центрируем иконку внутри 5 пробелов
                int innerWidth = 5;
                int padLeft = (innerWidth - icon.Length) / 2;

                Layout.WriteAt(cx - 3, y + 1, "│", woodColor);
                Layout.WriteAt(cx - 3 + 1 + padLeft, y + 1, icon, detailColor);
                Layout.WriteAt(cx + 3, y + 1, "│", woodColor);

                // Нижняя грань
                Layout.WriteAt(cx - 3, y + 2, "└─────┘", woodColor);

                // Ножки (центрированы под коробкой)
                // " // \\ " (длина 5) -> смещение -2 от центра
                Layout.WriteAt(cx - 2, y + 3, @"// \\", woodColor);
                // "//   \\" (длина 7) -> смещение -3 от центра
                Layout.WriteAt(cx - 3, y + 4, @"//   \\", woodColor);
            }
        }

        private static string GetAbilityNameRU(Ability a)
        {
            switch (a)
            {
                case Ability.Airborne: return "ПОЛЕТ";
                case Ability.Deathtouch: return "ЯД";
                case Ability.AntBased: return "МУРАВЬИ";
                case Ability.Hoarder: return "ПОИСК";
                case Ability.Unkillable: return "БЕССМЕРТИЕ";
                case Ability.SharpQuills: return "ШИПЫ";
                case Ability.BifurcatedStrike: return "РАЗДВОЕНИЕ";
                case Ability.Sprinter: return "БЕГУН";
                case Ability.MightyLeap: return "ПРЫЖОК";
                case Ability.TrifurcatedStrike: return "ТРОЙНОЙ";
                case Ability.Leader: return "ВОЖАК";
                default: return a.ToString().ToUpper();
            }
        }

        private static string GetTribeNameRU(Tribe t)
        {
            switch (t)
            {
                case Tribe.Canine: return "ВОЛК";
                case Tribe.Avian: return "ПТИЦА";
                case Tribe.Insect: return "НАСЕКОМОЕ";
                case Tribe.Reptile: return "ЯЩЕР";
                case Tribe.Hooved: return "ОЛЕНЬ";
                default: return "???";
            }
        }

        private static string[] GetHeadArt(Tribe tribe)
        {
            switch (tribe)
            {
                case Tribe.Canine:
                    return new string[] { @"  ▄   ▄  ", @" / \ / \ ", @"/ (o o) \", @"\   ^   /" };
                case Tribe.Avian:
                    return new string[] { @"  __^__  ", @" /     \ ", @"/ \ v / \", @"\  \ /  /" };
                case Tribe.Insect:
                    return new string[] { @" \ / \ / ", @"  \   /  ", @" ( O O ) ", @"  \___/  " };
                case Tribe.Reptile:
                    return new string[] { @"  _____  ", @" /     \ ", @"/ -   - \", @"\  ===  /" };
                case Tribe.Hooved:
                    return new string[] { @" \_   _/ ", @"  _\ /_  ", @" / o o \ ", @" \  O  / " };
                default:
                    return new string[] { @"  _____  ", @" /     \ ", @"/ ?   ? \", @"\   -   /" };
            }
        }
    }
}