using System;

namespace alpha_073_011626
{
    public static class GameConfig
    {
        // =========================================================
        // 1. ВИЗУАЛ И ЦВЕТА (VISUALS)
        // =========================================================
        public static class Colors
        {
            // --- Темы Боссов (Влияют только на UI и стол, не на карты) ---
            public static ConsoleColor ThemeBase = ConsoleColor.DarkYellow;      // Обычный бой
            public static ConsoleColor ThemeElite = ConsoleColor.Red;            // Элитный бой
            public static ConsoleColor ThemeProspector = ConsoleColor.Cyan;      // Старатель
            public static ConsoleColor ThemeAngler = ConsoleColor.Blue;          // Рыбак
            public static ConsoleColor ThemeTrapper = ConsoleColor.DarkYellow;   // Охотник
            public static ConsoleColor ThemeLeshy = ConsoleColor.DarkMagenta;    // Леший (Финал)
            public static ConsoleColor ThemeMoon = ConsoleColor.White;           // Фаза Луны

            // --- ЕДИНЫЙ ДИЗАЙН КАРТ ---
            // Рамка всегда Оранжевая (DarkYellow), Арт всегда Белый (White)
            public static ConsoleColor CardFrameCommon = ConsoleColor.DarkYellow;
            public static ConsoleColor CardArtDefault = ConsoleColor.White;

            // Состояния (UI карт)
            public static ConsoleColor CardFrameSelected = ConsoleColor.White;   // Выбранная карта
            public static ConsoleColor CardFrameSacrifice = ConsoleColor.Red;    // Режим жертвы

            // --- Специфичные карты (Исключения) ---
            public static ConsoleColor CardRare = ConsoleColor.Yellow;           // Редкие (Ярко-желтые)
            public static ConsoleColor CardObject = ConsoleColor.Gray;           // Булыжник, Дым
            public static ConsoleColor CardWood = ConsoleColor.DarkRed;          // Пень, Плотина, Ель
            public static ConsoleColor CardIce = ConsoleColor.Cyan;              // Замерзшие
            public static ConsoleColor CardSubmerged = ConsoleColor.Blue;        // Под водой

            // --- Статы (Классика) ---
            public static ConsoleColor StatAttackIcon = ConsoleColor.Cyan;       // Меч (Голубой)
            public static ConsoleColor StatAttackNum = ConsoleColor.Blue;        // Цифра атаки (Синяя)
            public static ConsoleColor StatHealthIcon = ConsoleColor.Red;        // Сердце (Красное)
            public static ConsoleColor StatHealthNum = ConsoleColor.Magenta;     // Цифра здоровья (Розовая)
        }

        // =========================================================
        // 2. БАЛАНС ИГРОКА (PLAYER BALANCE)
        // =========================================================
        public static class Balance
        {
            public static int MaxItems = 3;
            public static int StartLives = 2;
            public static int BossLivesNormal = 2;
            public static int BossLivesFinal = 3;
            public static int SquirrelsPerBattle = 10;
            public static int BonesFromKing = 4;
        }

        // =========================================================
        // 3. ПОВЕДЕНИЕ ЛЕШЕГО (AI SETTINGS)
        // =========================================================
        public static class AI
        {
            public static int[] SlotPriority = { 0, 1, 2, 3 };
            public static int DoublePlayChance = 40;
            public static bool UseRandomPlacement = true;
        }
    }
}