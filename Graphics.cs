using System;
using System.Text;

namespace alpha_073_011626
{
    public static class Graphics
    {
        // На Android/Termux лучше не делать буфер слишком широким, чтобы не ломать верстку
        public const int Width = 120;
        public const int Height = 50; // Чуть меньше, чтобы влезало на мобильные экраны

        private struct Pixel
        {
            public char Char;
            public ConsoleColor FColor;
            public ConsoleColor BColor;

            public bool IsEqualTo(Pixel other)
            {
                return Char == other.Char && FColor == other.FColor && BColor == other.BColor;
            }
        }

        private static Pixel[,] _buffer = new Pixel[Height, Width];
        private static Pixel[,] _screen = new Pixel[Height, Width];

        // Кэшируем StringBuilder, чтобы не выделять память каждый кадр
        private static StringBuilder _batchBuilder = new StringBuilder(Width);

        public static void Init()
        {
            Console.CursorVisible = false;
            Console.OutputEncoding = Encoding.UTF8;

            // Попытка задать размер окна (только для Windows)
            try
            {
                if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
                {
                    if (Console.WindowWidth < Width) Console.WindowWidth = Width;
                    if (Console.WindowHeight < Height + 1) Console.WindowHeight = Height + 1;
                    Console.BufferWidth = Width;
                    Console.BufferHeight = Height + 1;
                }
            }
            catch { /* Игнорируем ошибки на Linux/Android */ }

            ResetBuffer();
            // Заполняем экран "пустотой" для первого кадра
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    _screen[y, x] = new Pixel { Char = '\0' };
        }

        public static void ResetBuffer()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _buffer[y, x].Char = ' ';
                    _buffer[y, x].FColor = ConsoleColor.White;
                    _buffer[y, x].BColor = ConsoleColor.Black;
                }
            }
        }

        public static void Write(int x, int y, string text, ConsoleColor color = ConsoleColor.White, ConsoleColor back = ConsoleColor.Black)
        {
            if (y < 0 || y >= Height) return;

            for (int i = 0; i < text.Length; i++)
            {
                int px = x + i;
                if (px >= 0 && px < Width)
                {
                    _buffer[y, px].Char = text[i];
                    _buffer[y, px].FColor = color;
                    _buffer[y, px].BColor = back;
                }
            }
        }

        public static void ClearArea(int x, int y, int width, int height)
        {
            for (int i = 0; i < height; i++)
            {
                Write(x, y + i, new string(' ', width), ConsoleColor.White, ConsoleColor.Black);
            }
        }

        public static void Display()
        {
            Console.CursorVisible = false;

            // Проходим по каждой строке
            for (int y = 0; y < Height; y++)
            {
                int x = 0;
                while (x < Width)
                {
                    // Пропускаем пиксели, которые не изменились
                    if (_buffer[y, x].IsEqualTo(_screen[y, x]))
                    {
                        x++;
                        continue;
                    }

                    // Нашли изменение. Начинаем рисовать пакет (batch).
                    int startX = x;
                    ConsoleColor currentF = _buffer[y, x].FColor;
                    ConsoleColor currentB = _buffer[y, x].BColor;

                    _batchBuilder.Clear();

                    // Собираем строку, пока цвета совпадают и есть изменения
                    // ИЛИ пока просто цвета совпадают (чтобы перезаписать старый мусор)
                    while (x < Width &&
                           _buffer[y, x].FColor == currentF &&
                           _buffer[y, x].BColor == currentB &&
                           !_buffer[y, x].IsEqualTo(_screen[y, x])) // Рисуем только то, что изменилось
                    {
                        _batchBuilder.Append(_buffer[y, x].Char);
                        _screen[y, x] = _buffer[y, x]; // Обновляем экранный буфер
                        x++;
                    }

                    // Если мы остановились, но следующие пиксели имеют тот же цвет,
                    // мы можем продолжить сборку, если старый экран там тоже отличался.
                    // (Упрощенная логика для скорости: просто рисуем кусок)

                    if (_batchBuilder.Length > 0)
                    {
                        try
                        {
                            Console.SetCursorPosition(startX, y);
                            if (Console.ForegroundColor != currentF) Console.ForegroundColor = currentF;
                            if (Console.BackgroundColor != currentB) Console.BackgroundColor = currentB;
                            Console.Write(_batchBuilder.ToString());
                        }
                        catch
                        {
                            // Защита от вылетов при ресайзе терминала пользователем
                        }
                    }
                }
            }

            // Возврат курсора в безопасное место
            try { Console.SetCursorPosition(0, 0); } catch { }
        }
    }
}