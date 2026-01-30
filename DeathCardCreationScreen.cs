using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public static class DeathCardCreationScreen
    {
        public static void Run()
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // Защита: Если колода пуста (маловероятно, но возможно при читах/багах)
            if (Game.RunDeck == null || Game.RunDeck.Count < 3)
            {
                if (Game.RunDeck == null) Game.RunDeck = new List<string>();
                Game.RunDeck.Add("волк");
                Game.RunDeck.Add("жаба");
                Game.RunDeck.Add("ворон");
            }

            Dialog_system.DialogueSystem.PrintDialogue("Свет погас...");
            Thread.Sleep(1000);
            Dialog_system.DialogueSystem.PrintDialogue("Но я могу сохранить твою память.");
            Dialog_system.DialogueSystem.PrintDialogue("Мы создадим карту из того, что у тебя было.");

            // 1. ВЫБОР ЦЕНЫ
            Card costCard = PickCardPart("ВЫБЕРИ ЦЕНУ КАРТЫ");
            int finalCost = costCard.Cost;
            int finalBlood = costCard.BloodCost;

            // 2. ВЫБОР СТАТОВ
            Card statsCard = PickCardPart("ВЫБЕРИ ХАРАКТЕРИСТИКИ");
            int finalAtk = statsCard.Attack;
            int finalHp = statsCard.Health;

            // 3. ВЫБОР СИГИЛОВ
            Card sigilCard = PickCardPart("ВЫБЕРИ СПОСОБНОСТИ");
            List<Ability> finalSigils = new List<Ability>(sigilCard.Abilities);

            // 4. НАЗВАНИЕ
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            Dialog_system.DrawFace(FaceType.Leshy);

            // Очищаем область под лицом для ввода текста
            Graphics.ClearArea(0, 30, Graphics.Width, 20);

            string defaultName = $"DEATH #{SaveSystem.RunCount + 1}";
            string name = defaultName;

            Layout.WriteAt(Layout.BoardX, 35, "КАК МЫ НАЗОВЕМ ЕЁ?", ConsoleColor.Yellow);
            Layout.WriteAt(Layout.BoardX, 37, "> ", ConsoleColor.White);
            Graphics.Display();

            // Включаем курсор для ввода
            Console.CursorVisible = true;
            try
            {
                Console.SetCursorPosition(Layout.BoardX + 2, 37);
                string input = Console.ReadLine();

                // Проверка ввода
                if (!string.IsNullOrWhiteSpace(input))
                {
                    name = input.ToUpper();
                    // Ограничиваем длину имени, чтобы влезало в карту
                    if (name.Length > 9) name = name.Substring(0, 9);
                }
            }
            catch { }
            Console.CursorVisible = false;

            // 5. СОЗДАНИЕ И СОХРАНЕНИЕ
            CardDefinition deathCardDef = new CardDefinition(
                CardType.DeathCard,
                name,
                finalAtk,
                finalHp,
                finalCost,
                finalBlood,
                finalSigils,
                Tribe.None,
                CardRarity.Rare
            );

            // Добавляем созданную карту в глобальный список карт смерти игрока
            SaveSystem.PlayerDeathCards.Add(deathCardDef);

            // Увеличиваем счетчик забегов (для мета-прогрессии)
            SaveSystem.RunCount++;

            // Сохраняем данные на диск
            SaveSystem.Save();

            // 6. ПОКАЗ РЕЗУЛЬТАТА
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // Создаем объект Card для рендеринга
            Card result = new Card(CardType.DeathCard, name, finalAtk, finalHp, finalCost, finalBlood, finalSigils);

            Layout.WriteAt(Layout.BoardX, 10, "ВОТ ЧТО ОСТАЛОСЬ...", ConsoleColor.Cyan);
            CardRenderer.RenderCardRow(new Card[] { result }, 14, 0, null, Layout.BoardX);
            Graphics.Display();
            Thread.Sleep(3000);

            // 7. ЗАВЕРШЕНИЕ
            Dialog_system.DialogueSystem.PrintDialogue("Попробуй снова.");

            // ВАЖНО: Убрана команда Environment.Exit(0), чтобы игра не закрывалась
        }

        private static Card PickCardPart(string prompt)
        {
            // Берем 3 случайные карты из текущей колоды игрока для выбора
            Random r = new Random();
            List<string> options = Game.RunDeck.OrderBy(x => r.Next()).Take(3).ToList();

            // Если карт меньше 3 (например, игрок сжег все), добавляем заглушки
            while (options.Count < 3) options.Add("волк");

            List<Card> cards = options.Select(n => Card.CreateFromName(n)).ToList();

            int selection = 0;
            while (true)
            {
                Graphics.ResetBuffer();

                // Рисуем лицо Лешего на фоне
                Dialog_system.DrawFace(FaceType.Leshy);

                // Очищаем низ экрана для карт
                Graphics.ClearArea(0, 15, Graphics.Width, 40);

                Layout.WriteAt(Layout.BoardX, 18, prompt, ConsoleColor.Yellow);

                for (int i = 0; i < cards.Count; i++)
                {
                    int x = Layout.BoardX + (i * 14) - 14; // Распределяем карты по горизонтали
                    int sel = (i == selection) ? 0 : -1;

                    // Рисуем карту
                    CardRenderer.RenderCardRow(new Card[] { cards[i] }, 22, sel, null, x);

                    // Рисуем маркер выбора
                    if (i == selection)
                        Layout.WriteAt(x + 5, 20, "▼", ConsoleColor.Cyan);
                }

                Graphics.Display();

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
                    return cards[selection];
                }
            }
        }
    }
}