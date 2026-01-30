using System;

namespace alpha_073_011626
{
    public static class Layout
    {
        public const int LeftZoneX = 0;
        public const int BoardX = 40;
        public const int RightZoneX = 94;
        public const int MarginX = BoardX;

        public const int CandleX = 2;
        public const int BossCandleY = 2;
        public const int PlayerCandleY = 32;

        // --- ИСПРАВЛЕННЫЕ КООРДИНАТЫ ТОТЕМОВ ---
        // Смещены влево (X=18) и разнесены вертикально
        // Вражеский тотем сверху (Y=2)
        public const int EnemyTotemX = 18;
        public const int EnemyTotemY = 2;

        // Тотем игрока снизу (Y=27), ПОД весами, чтобы не перекрывать их
        public const int PlayerTotemX = 18;
        public const int PlayerTotemY = 27;
        // ---------------------------------------

        public static void Move(int x, int y)
        {
            int finalX = (x == -1) ? BoardX : x;
            try { Console.SetCursorPosition(finalX, y); } catch { }
        }

        public static void WriteAt(int x, int y, string text)
        {
            int finalX = (x == -1) ? BoardX : x;
            Graphics.Write(finalX, y, text, Console.ForegroundColor, Console.BackgroundColor);
        }

        public static void WriteAt(int x, int y, string text, ConsoleColor color)
        {
            int finalX = (x == -1) ? BoardX : x;
            Graphics.Write(finalX, y, text, color, ConsoleColor.Black);
        }

        public static void WriteAt(int x, int y, string text, ConsoleColor color, ConsoleColor backColor)
        {
            int finalX = (x == -1) ? BoardX : x;
            Graphics.Write(finalX, y, text, color, backColor);
        }

        public static void ClearLine(int y)
        {
            Graphics.ClearArea(0, y, Graphics.Width, 1);
        }

        public static void ClearArea(int x, int y, int width, int height)
        {
            Graphics.ClearArea(x, y, width, height);
        }
    }
}