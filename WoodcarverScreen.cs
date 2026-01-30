using System;
using System.Threading;

namespace alpha_073_011626
{
    public static class WoodcarverScreen
    {
        public static void Run()
        {
            // 1. ГЕНЕРАЦИЯ СЛУЧАЙНОГО ТОТЕМА ДЛЯ ВРАГА
            GenerateRandomEnemyTotem();

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            Dialog_system.DialogueSystem.PrintDialogue("УЗРИ МОЙ ТОТЕМ. ОН ДАРУЕТ СИЛУ МОИМ СУЩЕСТВАМ.");

            int centerX = Layout.BoardX + 15;
            int startY = 10;

            // 2. ОТРИСОВКА ТОТЕМА
            // Рисуем тотем, который теперь сохранен в BattleSystem
            DrawTotem(centerX, startY, BattleSystem.EnemyTotemTribe, BattleSystem.EnemyTotemAbility);

            // 3. ФОРМИРОВАНИЕ ОПИСАНИЯ
            string tribeName = GetTribeName(BattleSystem.EnemyTotemTribe);

            // Получаем описание способности (убираем лишние символы для красоты)
            string abilityDesc = AbilityDescriber.GetDescription(BattleSystem.EnemyTotemAbility, "").Replace(".", "").Trim();
            if (abilityDesc.Contains("-")) abilityDesc = abilityDesc.Split('-')[1].Trim();

            Layout.WriteAt(Layout.BoardX, 26, "ВРАГ ИСПОЛЬЗУЕТ ТОТЕМ:", ConsoleColor.Yellow);
            Layout.WriteAt(Layout.BoardX, 28, $"{tribeName} получают: {abilityDesc}", ConsoleColor.Red);

            Layout.WriteAt(Layout.BoardX, 35, "[НАЖМИТЕ ENTER, ЧТОБЫ ПРИНЯТЬ ВЫЗОВ]", ConsoleColor.Gray);

            Graphics.Display();
            Console.ReadKey(true);

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
        }

        private static void GenerateRandomEnemyTotem()
        {
            Random r = new Random();

            // Пул племен для врага (исключаем Белок, так как враг ими не играет обычно)
            Tribe[] tribes = {
                Tribe.Canine,   // Псовые
                Tribe.Insect,   // Насекомые
                Tribe.Avian,    // Птицы
                Tribe.Reptile,  // Рептилии
                Tribe.Hooved    // Копытные
            };
            BattleSystem.EnemyTotemTribe = tribes[r.Next(tribes.Length)];

            // Пул способностей (только те, что полезны врагу)
            Ability[] abilities = {
                Ability.Airborne,          // Полет
                Ability.Deathtouch,        // Смертельное касание
                Ability.MightyLeap,        // Прыжок (блокирует полет)
                Ability.SharpQuills,       // Шипы
                Ability.Stinky,            // Вонючка (ослабляет игрока)
                Ability.BifurcatedStrike,  // Двойной удар
                Ability.Waterborne         // Под водой (нельзя атаковать)
            };
            BattleSystem.EnemyTotemAbility = abilities[r.Next(abilities.Length)];
        }

        private static void DrawTotem(int x, int y, Tribe tribe, Ability ability)
        {
            ConsoleColor woodColor = ConsoleColor.Gray;
            ConsoleColor paintColor = ConsoleColor.Red;  // Тотем врага всегда зловеще-красный

            // 1. РИСУЕМ ГОЛОВУ (Зависит от племени)
            string[] headArt = GetHeadArt(tribe);
            foreach (string line in headArt)
            {
                DrawCenteredText(x, y++, line, paintColor);
            }

            // Шея
            DrawCenteredText(x, y++, @"  \___/  ", paintColor);

            // 2. РИСУЕМ ТЕЛО С СИМВОЛОМ
            string icon = AbilityInfo.GetIcon(ability);

            // Центрируем иконку внутри тела
            string bodyLine = (icon.Length == 1) ? $"│  {icon}  │" : $"│ {icon} │";

            DrawCenteredText(x, y++, @"  ┌───┐  ", woodColor);
            DrawCenteredText(x, y++, bodyLine, paintColor);
            DrawCenteredText(x, y++, @"  └───┘  ", woodColor);

            // Основание
            DrawCenteredText(x, y++, @"  // \\  ", woodColor);
            DrawCenteredText(x, y++, @" //   \\ ", woodColor);
        }

        // АРТ ГОЛОВ ТОТЕМА
        private static string[] GetHeadArt(Tribe tribe)
        {
            switch (tribe)
            {
                case Tribe.Canine: // Волк (Уши)
                    return new string[] {
                        @"   ▄   ▄   ",
                        @"  / \ / \  ",
                        @" / (o o) \ ",
                        @" \   ^   / "
                    };
                case Tribe.Avian: // Птица (Клюв)
                    return new string[] {
                        @"   __^__   ",
                        @"  /     \  ",
                        @" / \ v / \ ",
                        @" \  \ /  / "
                    };
                case Tribe.Insect: // Насекомое (Глаза и усики)
                    return new string[] {
                        @"  \ / \ /  ",
                        @"   \   /   ",
                        @"  ( O O )  ",
                        @"   \___/   "
                    };
                case Tribe.Reptile: // Рептилия (Плоская голова, змея)
                    return new string[] {
                        @"   _____   ",
                        @"  /     \  ",
                        @" / -   - \ ",
                        @" \  ===  / "
                    };
                case Tribe.Hooved: // Копытные (Рога)
                    return new string[] {
                        @"  \_   _/  ",
                        @"   _\ /_   ",
                        @"  / o o \  ",
                        @"  \  O  /  "
                    };
                default: // Неизвестно
                    return new string[] {
                        @"   _____   ",
                        @"  /     \  ",
                        @" / ?   ? \ ",
                        @" \   -   / "
                    };
            }
        }

        private static string GetTribeName(Tribe tribe)
        {
            switch (tribe)
            {
                case Tribe.Canine: return "ПСОВЫЕ (Волки, Кайоты)";
                case Tribe.Avian: return "ПТИЦЫ (Вороны, Воробьи)";
                case Tribe.Insect: return "НАСЕКОМЫЕ (Муравьи, Пчелы)";
                case Tribe.Reptile: return "РЕПТИЛИИ (Змеи, Жабы)";
                case Tribe.Hooved: return "КОПЫТНЫЕ (Олени, Лоси)";
                default: return "СУЩЕСТВА";
            }
        }

        private static void DrawCenteredText(int x, int y, string text, ConsoleColor color)
        {
            // x - это центр, поэтому смещаем влево на половину длины
            Layout.WriteAt(x - (text.Length / 2), y, text, color);
        }
    }
}