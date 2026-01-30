using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public static class DebugHelper
    {
        // Цвета для меню
        private const ConsoleColor HeaderColor = ConsoleColor.Cyan;
        private const ConsoleColor OptionColor = ConsoleColor.White;
        private const ConsoleColor WarningColor = ConsoleColor.Red;
        private const ConsoleColor ValueColor = ConsoleColor.Yellow;

        public static void Run()
        {
            while (true)
            {
                Console.CursorVisible = false;
                Console.BackgroundColor = ConsoleColor.DarkBlue;
                Console.Clear();

                DrawHeader("DEBUG MENU: ULTIMATE");

                Console.WriteLine($" [1] ИГРОК И РЕСУРСЫ  | HP: {Game.PlayerLives} | Зубы: {Game.Teeth} | Кости: {Game.Bones}");
                Console.WriteLine($" [2] УПРАВЛЕНИЕ КОЛОДОЙ | Карт: {Game.RunDeck.Count} | Уникальных: {Game.ObtainedRareCards.Count}");
                Console.WriteLine(" [3] БИТВЫ И БОССЫ");
                Console.WriteLine(" [4] СОБЫТИЯ НА КАРТЕ");
                Console.WriteLine(" [5] ВИЗУАЛ И ГАЛЕРЕЯ");
                Console.WriteLine($" [6] СИСТЕМНЫЕ ФЛАГИ | Смерти: {Game.StoryDeaths} | Говорят: {Game.TalkingCardsAwake}");
                Console.WriteLine(" [0] ВЕРНУТЬСЯ В ИГРУ");

                Console.Write("\n ВЫБОР: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1: Menu_Player(); break;
                    case ConsoleKey.D2: Menu_Deck(); break;
                    case ConsoleKey.D3: Menu_Battle(); break;
                    case ConsoleKey.D4: Menu_Events(); break;
                    case ConsoleKey.D5: ShowCardGallery(); break;
                    case ConsoleKey.D6: Menu_System(); break;
                    case ConsoleKey.D0:
                    case ConsoleKey.Escape:
                        Console.ResetColor();
                        Console.Clear();
                        Graphics.Init();
                        return;
                }
            }
        }

        // ==================================================================================
        //                                  1. ИГРОК
        // ==================================================================================
        private static void Menu_Player()
        {
            while (true)
            {
                Console.Clear();
                DrawHeader("МЕНЮ ИГРОКА");
                Console.WriteLine($" 1. [+1] Жизнь (Тек: {Game.PlayerLives})");
                Console.WriteLine($" 2. [-1] Жизнь");
                Console.WriteLine($" 3. [+5] Зубов (Тек: {Game.Teeth})");
                Console.WriteLine($" 4. [+5] Костей (Тек: {Game.Bones})");
                Console.WriteLine($" 5. [+1/+1] Уроборосу (Тек: {Game.OuroborosAttack}/{Game.OuroborosHealth})");
                Console.WriteLine($" 6. Выдать ВСЕ предметы");
                Console.WriteLine($" 7. Очистить предметы");
                Console.WriteLine($" 0. Назад");

                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.D1) Game.PlayerLives++;
                else if (k == ConsoleKey.D2) Game.PlayerLives = Math.Max(1, Game.PlayerLives - 1);
                else if (k == ConsoleKey.D3) Game.Teeth += 5;
                else if (k == ConsoleKey.D4) Game.Bones += 5;
                else if (k == ConsoleKey.D5) { Game.OuroborosAttack++; Game.OuroborosHealth++; }
                else if (k == ConsoleKey.D6)
                {
                    Game.Items.Clear();
                    Game.AddItem(ItemType.Scissors); Game.AddItem(ItemType.Hourglass); Game.AddItem(ItemType.SquirrelBottle);
                }
                else if (k == ConsoleKey.D7) Game.Items.Clear();
                else if (k == ConsoleKey.D0 || k == ConsoleKey.Escape) break;
            }
        }

        // ==================================================================================
        //                                  2. КОЛОДА
        // ==================================================================================
        private static void Menu_Deck()
        {
            while (true)
            {
                Console.Clear();
                DrawHeader("МЕНЮ КОЛОДЫ");
                Console.WriteLine(" 1. Добавить карту (Поиск по имени)");
                Console.WriteLine(" 2. Получить 'Колоду Бога' (МЕТА)");
                Console.WriteLine(" 3. Тест: Получить МУТАЦИЮ (5 сигилов)");
                Console.WriteLine(" 4. Тест: Создать КАРТУ СМЕРТИ");
                Console.WriteLine(" 5. Очистить колоду");
                Console.WriteLine(" 6. Сбросить список полученных Легендарок");
                Console.WriteLine(" 7. Показать список текущей колоды");
                Console.WriteLine(" 8. Выдать СЮЖЕТНУЮ КОЛОДУ (Горностай, Вонючка, Волк)");
                Console.WriteLine(" 0. Назад");

                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.D1) AddCardByName();
                else if (k == ConsoleKey.D2) GiveGodDeck();
                else if (k == ConsoleKey.D3)
                {
                    Graphics.Init();
                    CardChoiceScreen.RunEnhancedCardReward("ДЕБАГ: МУТАЦИЯ");
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                }
                else if (k == ConsoleKey.D4)
                {
                    Graphics.Init();
                    DeathCardCreationScreen.Run();
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                }
                else if (k == ConsoleKey.D5) Game.RunDeck.Clear();
                else if (k == ConsoleKey.D6)
                {
                    Game.ObtainedRareCards.Clear();
                    Console.WriteLine(" Список уникальности сброшен!");
                    Thread.Sleep(500);
                }
                else if (k == ConsoleKey.D7)
                {
                    Console.Clear();
                    Console.WriteLine(" --- КОЛОДА ---");
                    foreach (var c in Game.RunDeck) Console.WriteLine($" - {c}");
                    Console.ReadKey();
                }
                else if (k == ConsoleKey.D8)
                {
                    Game.RunDeck = new List<string> { "горностай", "вонючка", "малорослый волк", "волк" };
                    Console.WriteLine(" Выдана сюжетная колода.");
                    Thread.Sleep(500);
                }
                else if (k == ConsoleKey.D0 || k == ConsoleKey.Escape) break;
            }
        }

        private static void AddCardByName()
        {
            Console.Write("\n Введите часть имени карты: ");
            Console.CursorVisible = true;
            string input = Console.ReadLine();
            Console.CursorVisible = false;

            var match = CardConfig.CardDefinitions.Keys
                .FirstOrDefault(k => k.ToUpper().Contains(input.ToUpper()));

            if (match != null)
            {
                Game.RunDeck.Add(match);
                Console.WriteLine($" Добавлено: {match}");
                Thread.Sleep(500);
            }
            else
            {
                Console.WriteLine(" Карта не найдена.");
                Thread.Sleep(500);
            }
        }

        // ==================================================================================
        //                                  3. БИТВЫ
        // ==================================================================================
        private static void Menu_Battle()
        {
            while (true)
            {
                Console.Clear();
                DrawHeader("МЕНЮ БИТВ");
                Console.WriteLine(" 1. Обычная битва (Лес)");
                Console.WriteLine(" 2. Элитная битва (Тотем)");
                Console.WriteLine(" --- БОССЫ ---");
                Console.WriteLine(" 3. СТАРАТЕЛЬ (Лес)");
                Console.WriteLine(" 4. РЫБАК (Болота)");
                Console.WriteLine(" 5. ОХОТНИК (Снега)");
                Console.WriteLine(" 6. ЛЕШИЙ (Финал - 3 Фазы)");
                Console.WriteLine(" 0. Назад");

                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.D0 || k == ConsoleKey.Escape) break;

                PrepareBattleState();
                Graphics.Init();

                if (k == ConsoleKey.D1) BattleSystem.StartBattle(MapNodeType.Battle);
                else if (k == ConsoleKey.D2) BattleSystem.StartBattle(MapNodeType.EliteBattle);
                else if (k == ConsoleKey.D3) { Game.CurrentBiome = BiomeType.Forest; BattleSystem.StartBattle(MapNodeType.Boss, 10); }
                else if (k == ConsoleKey.D4) { Game.CurrentBiome = BiomeType.Wetlands; BattleSystem.StartBattle(MapNodeType.Boss, 10); }
                else if (k == ConsoleKey.D5) { Game.CurrentBiome = BiomeType.Snow; BattleSystem.StartBattle(MapNodeType.Boss, 10); }
                else if (k == ConsoleKey.D6) { Game.CurrentBiome = BiomeType.Final; Game.BossLives = 3; BattleSystem.StartBattle(MapNodeType.Boss, 99); }

                Console.BackgroundColor = ConsoleColor.DarkBlue;
            }
        }

        // ==================================================================================
        //                                  4. СОБЫТИЯ
        // ==================================================================================
        private static void Menu_Events()
        {
            string[] eventNames = {
                "Костер (Fire)", "Алтарь (Sacrifice)", "Рюкзак (Items)",
                "Трейдер (Trader)", "Охотники (Trapper)", "Резчица (Woodcarver)",
                "Микологи (Mycologist)", "Лорд Костей (BoneLord)", "Пещера (CaveTrial)",
                "Награда: Обычная", "Награда: Редкая", "Награда: Стоимость", "Награда: Племя"
            };

            while (true)
            {
                int sel = InputSystem.SelectMenuOption(eventNames);
                if (sel == -1) break;

                PrepareBattleState();
                Graphics.Init();

                switch (sel)
                {
                    case 0: CampfireScreen.Run(); break;
                    case 1: SacrificeScreen.Run(); break;
                    case 2: ItemSelectionScreen.Run(); break;
                    case 3: TraderScreen.Run(); break;
                    case 4: Game.Teeth += 10; TrapperShopScreen.Run(); break;
                    case 5: WoodcarverPlayerScreen.Run(); break;
                    case 6:
                        if (Game.RunDeck.Count > 0) Game.RunDeck.Add(Game.RunDeck[0]);
                        MycologistScreen.Run();
                        break;
                    case 7: BoneLordScreen.Run(); break;
                    case 8: CaveTrialScreen.Run(); break;
                    case 9: CardChoiceScreen.RunCommonCardReward(); break;
                    case 10: CardChoiceScreen.RunRareCardReward(); break;
                    case 11: CardChoiceScreen.RunCostChoice(); break;
                    case 12: CardChoiceScreen.RunTribeChoice(); break;
                }

                Console.BackgroundColor = ConsoleColor.DarkBlue;
            }
        }

        // ==================================================================================
        //                                  5. СИСТЕМА
        // ==================================================================================
        private static void Menu_System()
        {
            while (true)
            {
                Console.Clear();
                DrawHeader("СИСТЕМНЫЕ ФЛАГИ");
                Console.WriteLine($" 1. Биом: {Game.CurrentBiome}");
                Console.WriteLine($" 2. Туториал: {Game.IsTutorial}");
                Console.WriteLine($" 3. Дар Лорда Костей: {Game.HasBoneLordBoon}");
                Console.WriteLine($" 4. Тотем Игрока: {Game.PlayerTotemTribe} / {Game.PlayerTotemAbility}");
                Console.WriteLine($" 5. Смерти в сюжете: {Game.StoryDeaths}");
                Console.WriteLine($" 6. Говорящие карты: {Game.TalkingCardsAwake}");
                Console.WriteLine(" 0. Назад");

                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.D1)
                {
                    Game.CurrentBiome++;
                    if ((int)Game.CurrentBiome > 3) Game.CurrentBiome = 0;
                }
                else if (k == ConsoleKey.D2) Game.IsTutorial = !Game.IsTutorial;
                else if (k == ConsoleKey.D3) Game.HasBoneLordBoon = !Game.HasBoneLordBoon;
                else if (k == ConsoleKey.D4)
                {
                    Array tribes = Enum.GetValues(typeof(Tribe));
                    Array abils = Enum.GetValues(typeof(Ability));
                    Random r = new Random();
                    Game.PlayerTotemTribe = (Tribe)tribes.GetValue(r.Next(1, tribes.Length));
                    Game.PlayerTotemAbility = (Ability)abils.GetValue(r.Next(1, abils.Length));
                }
                else if (k == ConsoleKey.D5) Game.StoryDeaths = (Game.StoryDeaths + 1) % 4;
                else if (k == ConsoleKey.D6) Game.TalkingCardsAwake = !Game.TalkingCardsAwake;
                else if (k == ConsoleKey.D0 || k == ConsoleKey.Escape) break;
            }
        }

        // ==================================================================================
        //                                  ВСПОМОГАТЕЛЬНЫЕ
        // ==================================================================================

        private static void DrawHeader(string title)
        {
            Console.ForegroundColor = HeaderColor;
            Console.WriteLine("\n ==============================================");
            Console.WriteLine($"      {title}");
            Console.WriteLine(" ==============================================\n");
            Console.ForegroundColor = OptionColor;
        }

        private static void ShowCardGallery()
        {
            Graphics.Init();
            var allCards = CardConfig.CardDefinitions.Values
                .Where(c => !c.Name.StartsWith("1") && !c.Name.StartsWith("2") && c.Type != CardType.Empty && c.Type != CardType.Arrow)
                .Select(def => new Card(def.Type, def.Name, def.Attack, def.Health, def.Cost, def.BloodCost, def.Abilities, def.Tribe, def.Rarity))
                .ToList();

            int page = 0;
            int cardsPerPage = 8;
            int totalPages = (int)Math.Ceiling(allCards.Count / (double)cardsPerPage);

            while (true)
            {
                Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                Layout.WriteAt(Layout.BoardX, 2, $"ГАЛЕРЕЯ (Всего: {allCards.Count})", ConsoleColor.Yellow);
                Layout.WriteAt(Layout.BoardX, 3, $"Страница {page + 1}/{totalPages} | <- -> | ESC Выход", ConsoleColor.Gray);

                int start = page * cardsPerPage;
                int end = Math.Min(start + cardsPerPage, allCards.Count);

                List<Card> row1 = new List<Card>();
                List<Card> row2 = new List<Card>();

                for (int i = start; i < end; i++)
                {
                    if (row1.Count < 4) row1.Add(allCards[i]);
                    else row2.Add(allCards[i]);
                }

                if (row1.Count > 0) CardRenderer.RenderCardRow(row1.ToArray(), 6, -1, null, Layout.BoardX);
                if (row2.Count > 0) CardRenderer.RenderCardRow(row2.ToArray(), 18, -1, null, Layout.BoardX);

                Graphics.Display();

                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.RightArrow && page < totalPages - 1) page++;
                else if (k == ConsoleKey.LeftArrow && page > 0) page--;
                else if (k == ConsoleKey.Escape || k == ConsoleKey.Backspace)
                {
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    return;
                }
            }
        }

        private static void GiveGodDeck()
        {
            Game.RunDeck = new List<string> {
                "уроборос", "богомол бог", "амальгама", "ураюли", "человек мотылек",
                "гризли", "акула", "вожак", "крысиный король", "луна"
            };
            Game.Items.Clear();
            Game.AddItem(ItemType.Scissors);
            Game.AddItem(ItemType.Hourglass);
            Game.AddItem(ItemType.BlackGoat);
            Game.Bones = 20;
            Game.Teeth = 50;
            Console.WriteLine(" ЧИТЫ АКТИВИРОВАНЫ! Нажмите любую кнопку...");
            Console.ReadKey();
        }

        private static void PrepareBattleState()
        {
            if (Game.RunDeck == null || Game.RunDeck.Count < 4)
            {
                // ИСПРАВЛЕНО: Белка удалена из дебага
                Game.RunDeck = new List<string> { "волк", "горностай", "жаба", "ворон" };
            }
            if (Game.Items.Count == 0) Game.AddItem(ItemType.SquirrelBottle);
            Game.PlayerLives = 2;
            Game.CandlesVisible = true;
            Game.BossLives = 0;
            Game.IsTutorial = false;
            ScaleSystem.Reset();
        }
    }
}