using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using static alpha_073_011626.Dialog_system;

namespace alpha_073_011626
{
    public static class Game
    {
        // Инициализация из конфига
        public static ConsoleColor GlobalThemeColor = GameConfig.Colors.ThemeBase;

        public static bool IsTutorial = false;
        public static bool IsEndlessRun = false;
        public static bool IsFirstRun = false;
        public static int StoryDeaths = 0;
        public static bool TalkingCardsAwake = false;
        public static int PlayerLives = GameConfig.Balance.StartLives; // ИЗ КОНФИГА
        public static int BossLives = 0;
        public static bool CandlesVisible = false;
        public static int Bones = 0;
        public static int Teeth = 0;
        public static int OuroborosAttack = 1;
        public static int OuroborosHealth = 1;
        public static List<string> RunDeck = new List<string>();
        public static List<ItemType> Items = new List<ItemType>();

        // Используем свойство для доступа к константе из конфига
        public static int MaxItems => GameConfig.Balance.MaxItems;

        public static HashSet<string> ObtainedRareCards = new HashSet<string>();
        public static BiomeType CurrentBiome = BiomeType.Forest;
        public static bool LevelTransitionTriggered = false;
        public static bool HasBoneLordBoon = false;
        public static Tribe PlayerTotemTribe = Tribe.None;
        public static Ability PlayerTotemAbility = Ability.None;
        public static PlayerHand PlayerArm = new PlayerHand();

        public static void SetupConsole()
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }
            try { Console.CursorVisible = false; } catch { }
            Graphics.Init();
        }

        public static void AddItem(ItemType item)
        {
            if (Items.Count < MaxItems) Items.Add(item);
        }

        public static void ValidateDeck()
        {
            if (RunDeck == null) RunDeck = new List<string>();
            for (int i = RunDeck.Count - 1; i >= 0; i--)
            {
                string cardName = RunDeck[i];
                if (string.IsNullOrWhiteSpace(cardName) || cardName.Equals("белка", StringComparison.OrdinalIgnoreCase))
                {
                    RunDeck.RemoveAt(i);
                    continue;
                }
                Card testCard = Card.CreateFromName(cardName);
                if (testCard.Type == CardType.Empty || testCard.Type == CardType.Unknown)
                {
                    RunDeck.RemoveAt(i);
                }
            }
        }

        public static void RenderBattleFrame(Card[] enemyQueue, Card[] enemyBoard, Card[] playerBoard, int selectedSlot = -1)
        {
            Graphics.ResetBuffer();
            ScaleSystem.RenderScales();

            // UI использует глобальную тему
            Layout.WriteAt(Layout.LeftZoneX + 2, 28, $"КОСТИ: {Bones} ☠  ЗУБЫ: {Teeth} ▼", GlobalThemeColor);

            object[] visualQueue = new object[4];
            for (int i = 0; i < 4; i++)
            {
                visualQueue[i] = (enemyQueue[i] == null || enemyQueue[i].IsEmpty) ? "стрелка" : (object)enemyQueue[i];
            }

            RenderLayout(visualQueue, enemyBoard, playerBoard, selectedSlot);

            RenderTotem(Layout.EnemyTotemX, Layout.EnemyTotemY, BattleSystem.EnemyTotemTribe, BattleSystem.EnemyTotemAbility, false);
            RenderTotem(Layout.PlayerTotemX, Layout.PlayerTotemY, PlayerTotemTribe, PlayerTotemAbility, true);

            if (CandlesVisible)
            {
                if (BossLives > 0) RenderCandles(Layout.CandleX, Layout.BossCandleY, BossLives, true);
                RenderCandles(Layout.CandleX, Layout.PlayerCandleY, PlayerLives, false);
            }

            RenderDecksInBattle(BattleSystem.Squirrels, BattleSystem.CurrentDeck != null ? BattleSystem.CurrentDeck.Count : 0);
            RenderItems();
        }

        private static void RenderLayout(object topRow, object midRow, object botRow, int selectedSlotIndex = -1)
        {
            Card[] cTop = ConvertToCards(topRow as object[]);
            Card[] cMid = ConvertToCards(midRow as object[]);
            Card[] cBot = ConvertToCards(botRow as object[]);

            CardRenderer.RenderCardRow(cTop, 2, -1, null, Layout.BoardX);
            CardRenderer.RenderCardRow(cMid, 12, -1, null, Layout.BoardX);
            CardRenderer.RenderCardRow(cBot, 22, selectedSlotIndex, null, Layout.BoardX);
        }

        private static Card[] ConvertToCards(object[] row)
        {
            Card[] result = new Card[4];
            if (row == null)
            {
                for (int i = 0; i < 4; i++) result[i] = Card.CreateEmpty();
                return result;
            }

            for (int i = 0; i < 4; i++)
            {
                if (i >= row.Length) result[i] = Card.CreateEmpty();
                else if (row[i] is Card c) result[i] = c;
                else if (row[i] is string s) result[i] = Card.CreateFromName(s);
                else result[i] = Card.CreateEmpty();
            }

            return result;
        }

        public static void AnimateCandleLoss(bool isBoss)
        {
            int currentLives = isBoss ? BossLives : PlayerLives;
            int candleIndex = currentLives - 1;
            if (candleIndex < 0) candleIndex = 0;

            int x = Layout.CandleX;
            int y = isBoss ? Layout.BossCandleY : Layout.PlayerCandleY;
            int cx = x + (candleIndex * 5);

            Layout.WriteAt(cx, y, "  ~  ", ConsoleColor.Gray);
            Layout.WriteAt(cx + 1, y, "   ", ConsoleColor.Black);
            Graphics.Display();
            Thread.Sleep(300);

            Layout.WriteAt(cx, y - 1, "  ~  ", ConsoleColor.Gray);
            Layout.WriteAt(cx, y, "     ", ConsoleColor.Black);
            Graphics.Display();
            Thread.Sleep(300);

            Layout.WriteAt(cx, y - 1, "     ", ConsoleColor.Black);

            if (!isBoss)
            {
                Layout.WriteAt(cx, y, "  |  ", ConsoleColor.Gray);
            }
            else
            {
                Layout.WriteAt(cx, y + 1, "     ", ConsoleColor.Black);
                Layout.WriteAt(cx, y + 2, "     ", ConsoleColor.Black);
                Layout.WriteAt(cx, y + 3, "     ", ConsoleColor.Black);
            }

            Graphics.Display();
            Thread.Sleep(500);
        }

        private static void RenderCandles(int x, int y, int count, bool isBoss)
        {
            ConsoleColor waxColor = ConsoleColor.White;
            ConsoleColor flameColor = isBoss ? ConsoleColor.Red : ConsoleColor.Yellow;

            for (int i = 0; i < count; i++)
            {
                int cx = x + (i * 5);
                Layout.WriteAt(cx, y, " ( ) ", flameColor);
                Layout.WriteAt(cx + 1, y, " ^ ", flameColor);
                Layout.WriteAt(cx, y + 1, " | | ", waxColor);
                Layout.WriteAt(cx, y + 2, " | | ", waxColor);
                Layout.WriteAt(cx, y + 3, @"/___\", waxColor);
            }
        }

        private static void RenderTotem(int x, int y, Tribe tribe, Ability ability, bool isPlayer)
        {
            if (tribe == Tribe.None) return;

            ConsoleColor headColor = isPlayer ? GlobalThemeColor : ConsoleColor.DarkRed;
            ConsoleColor iconColor = isPlayer ? ConsoleColor.Cyan : ConsoleColor.Red;
            ConsoleColor woodColor = ConsoleColor.Gray;

            Layout.WriteAt(x, y, @"  ___  ", headColor);
            Layout.WriteAt(x, y + 1, GetTribeFace(tribe).PadLeft(7).PadRight(7), headColor);
            Layout.WriteAt(x, y + 2, @"  \_/  ", headColor);

            if (ability != Ability.None)
            {
                string icon = AbilityInfo.GetIcon(ability);
                string bodyLine = (icon.Length == 1) ? $"│  {icon}  │" : $"│ {icon} │";
                Layout.WriteAt(x, y + 3, @"  ┌───┐  ", woodColor);
                Layout.WriteAt(x, y + 4, bodyLine, iconColor);
                Layout.WriteAt(x, y + 5, @"  └───┘  ", woodColor);
            }
            else
            {
                Layout.WriteAt(x, y + 3, @"  | |  ", woodColor);
                Layout.WriteAt(x, y + 4, @" ┌───┐ ", woodColor);
                Layout.WriteAt(x, y + 5, @" └───┘ ", woodColor);
            }

            Layout.WriteAt(x, y + 6, @"  // \\  ", woodColor);
            Layout.WriteAt(x, y + 7, @" //   \\ ", woodColor);
        }

        private static string GetTribeFace(Tribe tribe)
        {
            switch (tribe)
            {
                case Tribe.Canine: return " (oo) ";
                case Tribe.Avian: return @" \^/ ";
                case Tribe.Insect: return " O O ";
                case Tribe.Reptile: return " - - ";
                case Tribe.Hooved: return " ^ ^ ";
                default: return " ? ? ";
            }
        }

        public static void RenderItems(bool isActiveSelection = false, int selectedIndex = -1)
        {
            int startX = Layout.RightZoneX;
            int startY = 2;

            Layout.ClearArea(startX, startY - 2, 30, 8);
            Layout.WriteAt(startX, startY - 2, "ПРЕДМЕТЫ", GlobalThemeColor);

            for (int i = 0; i < MaxItems; i++)
            {
                ItemType item = (i < Items.Count) ? Items[i] : ItemType.None;
                string[] art = ItemData.Art[item];
                int itemX = startX + (i * 8);

                if (isActiveSelection && i == selectedIndex)
                    Layout.WriteAt(itemX, startY - 1, "  ▼  ", ConsoleColor.Cyan);

                ConsoleColor c = (item == ItemType.None) ? ConsoleColor.Gray : ConsoleColor.White;
                for (int row = 0; row < art.Length; row++)
                    Layout.WriteAt(itemX, startY + row, art[row], c);
            }
        }

        public static void RenderDecksInBattle(int squirrelCount, int deckCount)
        {
            int deckX = Layout.RightZoneX;
            int startY = 13;

            Layout.ClearArea(deckX, startY - 2, 16, 28);
            Layout.WriteAt(deckX, startY - 2, $"БЕЛКИ ({squirrelCount})", GlobalThemeColor);

            if (squirrelCount > 0)
            {
                for (int i = 0; i < ArtSquirrelDeck.Length; i++)
                    Layout.WriteAt(deckX, startY - 1 + i, ArtSquirrelDeck[i], GlobalThemeColor);
            }

            int mainDeckY = startY + 13;
            Layout.WriteAt(deckX, mainDeckY - 2, $"КОЛОДА ({deckCount})", GlobalThemeColor);

            if (deckCount > 0)
            {
                for (int i = 0; i < ArtMainDeck.Length; i++)
                    Layout.WriteAt(deckX, mainDeckY - 1 + i, ArtMainDeck[i], GlobalThemeColor);
            }
        }

        public static readonly string[] ArtSquirrelDeck =
        {
            @"┌─────────┐",
            @"│ * / \ * │",
            @"│ ' \_/ ' │",
            @"│ _  (\_  │",
            @"│( \ ( '> │",
            @"│ ) \/ )= │",
            @"│(_(_ )_  │",
            @"│ ' / \ ' │",
            @"│ * \_/ * │",
            @"└─────────┘"
        };

        public static readonly string[] ArtMainDeck =
        {
            @"┌─────────┐",
            @"│ * / \ * │",
            @"│ ' \ / ' │",
            @"│   ___   │",
            @"│  /   \  │",
            @"│  \___/  │",
            @"│         │",
            @"│ ' / \ ' │",
            @"│ * \ / * │",
            @"└─────────┘"
        };

        public class PlayerHand
        {
            public List<Card> Cards = new List<Card>();

            public void Draw(string cardName) => Cards.Add(Card.CreateFromName(cardName));

            public void Render(int selectedIndex = -1)
            {
                if (Cards.Count == 0) return;

                int startY = 36;
                int startX = Layout.BoardX;
                int gapX = 12;
                int gapY = 11;
                int cardsPerRow = 5;

                for (int i = 0; i < Cards.Count; i++)
                {
                    int row = i / cardsPerRow;
                    int col = i % cardsPerRow;
                    int x = startX + (col * gapX);
                    int y = startY + (row * gapY);
                    int localSelection = (i == selectedIndex) ? 0 : -1;
                    Card[] singleCard = { Cards[i] };
                    CardRenderer.RenderCardRow(singleCard, y, localSelection, null, x);
                }
            }
        }

        public class Deck
        {
            private Stack<string> cards = new Stack<string>();

            public Deck(IEnumerable<string> cardNames)
            {
                var list = new List<string>(cardNames);
                Random rnd = new Random();
                list = list.OrderBy(x => rnd.Next()).ToList();
                foreach (var card in list) cards.Push(card);
            }

            public int Count => cards.Count;
            public string Draw() => cards.Count > 0 ? cards.Pop() : null;
            public List<string> GetContentList() => new List<string>(cards);

            public void RemoveSpecificCard(string name)
            {
                List<string> list = new List<string>(cards);
                list.Remove(name);
                cards.Clear();
                for (int i = list.Count - 1; i >= 0; i--) cards.Push(list[i]);
            }
        }
    }
}