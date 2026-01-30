using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public static class TalkingCardSystem
    {
        private static Random _rng = new Random();

        // Шанс, что карта заговорит при действии (30%)
        private const int ChanceToSpeak = 30;

        // === ФРАЗЫ ГОРНОСТАЯ (P03) ===
        private static readonly string[] StoatPlayPhrases = {
            "Плохой ход.",
            "Серьезно?",
            "Тотальная ошибка.",
            "Зачем ты меня сюда положил?",
            "У него в колоде есть карты получше.",
            "Скукотища."
        };

        private static readonly string[] StoatWinPhrases = {
            "Повезло.",
            "Наконец-то.",
            "Мы еще не выбрались.",
            "Не расслабляйся."
        };

        // === ФРАЗЫ ВОНЮЧКИ (Гримора) ===
        private static readonly string[] StinkbugPlayPhrases = {
            "Ох, мои старые кости...",
            "Здесь так холодно.",
            "Он не видит меня?",
            "Я чувствую запах смерти.",
            "Будь осторожен, дорогой."
        };

        // === ФРАЗЫ МАЛОРОСЛОГО ВОЛКА (Магнификус) ===
        private static readonly string[] WolfPlayPhrases = {
            "БОЛЬ...",
            "ОСВОБОДИ МЕНЯ.",
            "ОН СЛЕП...",
            "МОЙ ГЛАЗ...",
            "ТЬМА..."
        };

        // === РЕАКЦИИ НА БОССОВ ===
        public static void ReactToBossStart(FaceType bossType)
        {
            if (!Game.TalkingCardsAwake) return;

            string speaker = "";
            string text = "";

            switch (bossType)
            {
                case FaceType.Prospector:
                    speaker = "ГОРНОСТАЙ";
                    text = "Старатель... Он убьет твое золото. Следи за мулом.";
                    break;
                case FaceType.Angler:
                    speaker = "КЛОП";
                    text = "Рыбак... Он ворует существ. Не давай ему сильных карт.";
                    break;
                case FaceType.Trapper: // Или Trader
                    speaker = "ВОЛК";
                    text = "ОХОТНИК... ОН ПРОДАЕТ НАШИ ШКУРЫ.";
                    break;
                case FaceType.Leshy: // Финал
                    speaker = "ГОРНОСТАЙ";
                    text = "Это он. Перезагрузка близко.";
                    break;
            }

            if (speaker != "")
            {
                PrintCardDialog(speaker, text);
            }
        }

        // === РЕАКЦИЯ НА РАЗЫГРЫВАНИЕ КАРТЫ ===
        public static void OnCardPlayed(string cardName)
        {
            if (!Game.TalkingCardsAwake) return;
            if (_rng.Next(100) > ChanceToSpeak) return; // Не говорим каждый раз

            string nameUpper = cardName.ToUpper();

            if (nameUpper.Contains("ГОРНОСТАЙ"))
            {
                Speak(StoatPlayPhrases, "ГОРНОСТАЙ");
            }
            else if (nameUpper.Contains("ВОНЮЧКА") || nameUpper.Contains("КЛОП"))
            {
                Speak(StinkbugPlayPhrases, "КЛОП");
            }
            else if (nameUpper.Contains("МАЛ. ВОЛК") || nameUpper.Contains("МАЛОРОСЛЫЙ"))
            {
                Speak(WolfPlayPhrases, "ВОЛК");
            }
        }

        // === РЕАКЦИЯ НА ПОБЕДУ ===
        public static void OnBattleWon()
        {
            if (!Game.TalkingCardsAwake) return;
            if (_rng.Next(100) > 40) return;

            // Проверяем, есть ли говорящие карты в колоде (они всегда есть в сюжете, но для надежности)
            Speak(StoatWinPhrases, "ГОРНОСТАЙ");
        }

        // === ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ===
        private static void Speak(string[] phrases, string speakerName)
        {
            string phrase = phrases[_rng.Next(phrases.Length)];
            PrintCardDialog(speakerName, phrase);
        }

        private static void PrintCardDialog(string name, string text)
        {
            // Чтобы диалог карты был заметен, используем разные цвета
            ConsoleColor color = ConsoleColor.Cyan;
            if (name == "ВОЛК") color = ConsoleColor.Red;
            if (name == "КЛОП") color = ConsoleColor.Green;

            // Временная пауза перед репликой
            Thread.Sleep(300);

            // Рисуем чуть ниже основного диалога Лешего (Y=40), чтобы не перекрывать его
            int dialogY = 40;
            Layout.ClearArea(Layout.BoardX, dialogY, 60, 2);

            string formatted = $"{name}: \"{text}\"";

            // Посимвольный вывод
            int startX = Layout.BoardX;
            for (int i = 0; i < formatted.Length; i++)
            {
                Graphics.Write(startX + i, dialogY, formatted[i].ToString(), color, ConsoleColor.Black);
                Graphics.Display();
                Thread.Sleep(20);
            }

            Thread.Sleep(1500); // Даем время прочитать
            Layout.ClearArea(Layout.BoardX, dialogY, 60, 2); // Стираем
            Graphics.Display();
        }
    }
}