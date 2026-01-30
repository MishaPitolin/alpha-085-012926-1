using System;

namespace alpha_073_011626
{
    public static class ScaleSystem
    {
        public static int Balance { get; set; } = 0;
        public const int MaxWin = 5;

        public static void Reset()
        {
            Balance = 0;
        }

        public static void AddDamage(int damage, bool isPlayerDamage)
        {
            if (isPlayerDamage) Balance += damage;
            else Balance -= damage;
        }

        public static void AddTooth(int amount, bool isPlayerDamage)
        {
            AddDamage(amount, isPlayerDamage);
        }

        public static void RenderScales()
        {
            int startX = Layout.LeftZoneX + 2;
            int startY = 12;

            Layout.ClearArea(startX, startY, 40, 12);

            int visualBalance = Math.Max(-MaxWin, Math.Min(MaxWin, Balance));

            // --- КАЛИБРОВКА СТРЕЛКИ ---
            // Строка: |___|___|___|___|-|___|___|___|___|
            // Длина 37 символов. Центр (-) это индекс 17.
            int centerIndex = 17;

            // Шаг 3 (3 * 5 = 15). 17 + 15 = 32 (влезает в 37).
            // При старом шаге 4: 17 + 20 = 37 (вылет за границу).
            int step = 3;

            int arrowIndex = centerIndex + (visualBalance * step);

            char[] arrowLine = new string(' ', 38).ToCharArray();
            if (arrowIndex >= 0 && arrowIndex < arrowLine.Length) arrowLine[arrowIndex] = '↓';

            void D(int off, string s) => Graphics.Write(startX, startY + off, s);

            D(0, new string(arrowLine));
            D(1, "|___|___|___|___|-|___|___|___|___|");

            // Координаты начала чаш (левый верхний угол спрайта чаши)
            int lx = 0, ly = 0;
            int rx = 0, ry = 0;

            // --- ОТРИСОВКА ВЕСОВ ---

            if (Balance == 0)
            {
                // === РОВНО ===
                D(2, @"    _------------+------------_    ");
                D(3, @"   / \          | |          / \   ");
                D(4, @"  /   \         | |         /   \  ");
                D(5, @" /     \        | |        /     \ ");
                D(6, @"/-_____-\       | |       /-_____-\");
                D(7, @"                | |                ");
                D(8, @"                | |                ");

                // Координаты для отрисовки зубов (должны совпадать со строкой 6)
                lx = startX + 2; ly = startY + 6;
                rx = startX + 27; ry = startY + 6;
            }
            else if (Balance > 0)
            {
                // === ИГРОК ВЕДЕТ (ПРАВАЯ ТЯЖЕЛЕЕ/НИЖЕ) ===
                D(2, @"    _------------+--               ");
                D(3, @"   / \          | | \__________    ");
                D(4, @"  /   \         | |          / \   ");
                D(5, @" /     \        | |         /   \  ");
                D(6, @"/-_____-\       | |        /     \ ");
                D(7, @"                | |       /-_____-\");
                D(8, @"                | |                ");

                lx = startX + 2; ly = startY + 6;  // Левая выше
                rx = startX + 28; ry = startY + 7; // Правая ниже и правее из-за наклона
            }
            else
            {
                // === ВРАГ ВЕДЕТ (ЛЕВАЯ ТЯЖЕЛЕЕ/НИЖЕ) ===
                D(2, @"               --+------------_    ");
                D(3, @"    __________/ | |          / \   ");
                D(4, @"   / \          | |         /   \  ");
                D(5, @"  /   \         | |        /     \ ");
                D(6, @" /     \        | |       /-_____-\");
                D(7, @"/-_____-\       | |                ");
                D(8, @"                | |                ");

                lx = startX + 1; ly = startY + 7; // Левая ниже и левее
                rx = startX + 27; ry = startY + 6; // Правая выше
            }

            D(8, @"            ___/| |\___            ");
            D(9, @"           /-_________-\           ");

            // --- ОТРИСОВКА ЗУБОВ ---
            int leftTeeth = (Balance < 0) ? Math.Abs(Balance) : 0;
            int rightTeeth = (Balance > 0) ? Balance : 0;

            DrawTeethPile(lx, ly, leftTeeth);
            DrawTeethPile(rx, ry, rightTeeth);
        }

        private static void DrawTeethPile(int cupX, int cupY, int count)
        {
            if (count <= 0) return;

            string[] symbols = { "*" };
            Random r = new Random(count + cupX * 10);

            // Ограничиваем визуальное кол-во, чтобы не переполнять графику
            int visualCount = Math.Min(count, 9);

            for (int i = 0; i < visualCount; i++)
            {
                int dx = 0;
                int dy = 0;

                // --- ЖЕСТКАЯ ЛОГИКА УКЛАДКИ ---
                // Чаша внутри выглядит как 5 символов: _____
                // Индексы смещения: 0 1 2 3 4
                // Смещение от cupX: +2 (чтобы попасть внутрь /- )

                if (i < 3) // 1-й слой (4 зуба)
                {
                    dx = 2 + i;
                    dy = 0;
                }
                else if (i < 7) // 2-й слой (3 зуба)
                {
                    dx = 2 + (i - 4) + 1; // Чуть смещаем к центру
                    dy = -1;
                }
                else // 3-й слой (2 зуба)
                {
                    dx = 3 + (i - 7);
                    dy = -2;
                }

                string symbol = symbols[r.Next(symbols.Length)];
                Graphics.Write(cupX + dx, cupY + dy, symbol, ConsoleColor.Yellow, ConsoleColor.Black);
            }
        }
    }
}