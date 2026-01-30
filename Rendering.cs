using System;
using System.Collections.Generic;
using System.Linq;

namespace alpha_073_011626
{
    public class CardRenderer
    {
        private static Dictionary<CardType, string[]> _cardArt = new Dictionary<CardType, string[]>();
        private static Dictionary<string, string[]> _nameSpecificArt = new Dictionary<string, string[]>();

        static CardRenderer()
        {
            InitializeCardArt();
        }

        // --- РАЗМЕРЫ КАРТЫ (ШИРИНА 11 СИМВОЛОВ) ---
        private const string TopFrame = @"┌─────────┐";
        private const string BottomFrame = @"└─────────┘";
        private const string DottedLine = @"│.........│";
        private const string EmptyLine = @"│         │";

        public static readonly string[] ArtEmptySlot = new string[]
        {
            @"┌─────────┐",
            @"│         │",
            @"│         │",
            @"│         │",
            @"│         │",
            @"│         │",
            @"│         │",
            @"│         │",
            @"│         │",
            @"└─────────┘"
        };

        public static readonly string[] ArtSubmerged = new string[]
        {
            TopFrame,
            @"│  ~~~~~  │",
            DottedLine,
            @"│  ~   ~  │",
            @"│ ~  ~  ~ │",
            @"│  ~   ~  │",
            @"│ ~  ~  ~ │",
            DottedLine,
            EmptyLine,
            BottomFrame
        };

        public static void RenderCardRow(Card[] cards, int startY, int selectedIndex = -1, List<int> markedIndices = null, int overrideX = -1)
        {
            int startX = (overrideX == -1) ? Layout.BoardX : overrideX;
            if (cards == null || cards.Length == 0) return;

            if (cards[0] != null && cards[0].Type == CardType.TheMoon)
            {
                if (startY == 2) RenderGiantMoon(cards[0], startX, startY);
                return;
            }

            for (int row = 0; row < 10; row++)
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    int cardX = startX + (i * 12);
                    Card card = cards[i];

                    // 1. ПУСТОЙ СЛОТ
                    if (card == null || card.IsEmpty)
                    {
                        bool isSelected = (i == selectedIndex);
                        // Выбранный слот - Белый, Невыбранный - Цвет Темы (обычно DarkYellow)
                        ConsoleColor slotColor = isSelected ? ConsoleColor.White : Game.GlobalThemeColor;
                        string emptyLine = (row < ArtEmptySlot.Length) ? ArtEmptySlot[row] : @"           ";
                        Graphics.Write(cardX, startY + row, emptyLine, slotColor, ConsoleColor.Black);
                        continue;
                    }

                    // 2. ЦВЕТ РАМКИ
                    // ПРИНУДИТЕЛЬНО используем DarkYellow для обычных карт (как на поле)
                    ConsoleColor frameColor = ConsoleColor.DarkYellow;

                    // Логика переопределения
                    if (markedIndices != null && markedIndices.Contains(i)) frameColor = ConsoleColor.Red; // Жертва
                    else if (i == selectedIndex) frameColor = ConsoleColor.White; // ВЫБРАННАЯ КАРТА - БЕЛАЯ
                    else if (card.Rarity == CardRarity.Rare) frameColor = ConsoleColor.Yellow; // Редкая - Ярко-желтая
                    else if (card.Type == CardType.Pelt_Golden || card.Name.Contains("ЗОЛОТ")) frameColor = ConsoleColor.Yellow;
                    else if (card.Type == CardType.FrozenOpossum) frameColor = ConsoleColor.Cyan;
                    else if (card.Type == CardType.Arrow) frameColor = ConsoleColor.Cyan;

                    // Объекты (Камни, Дым) - Серые (Gray)
                    else if (card.Type == CardType.Boulder || card.Type == CardType.Smoke)
                        frameColor = ConsoleColor.Gray;

                    // Дерево (Пни, Плотины) - Темно-красные
                    else if (card.Type == CardType.Stump || card.Name.Contains("ПЛОТИНА") || card.Name.Contains("ЕЛЬ"))
                        frameColor = ConsoleColor.DarkRed;

                    // 3. ВЫБОР АРТА
                    string[] artArray = GetArtArray(card);

                    if (card.HasAbility(Ability.Waterborne) && ShouldRenderSubmerged(card))
                    {
                        artArray = ArtSubmerged;
                        if (i != selectedIndex && (markedIndices == null || !markedIndices.Contains(i)))
                            frameColor = ConsoleColor.Blue;
                    }

                    string line = (row < artArray.Length) ? artArray[row] : @"           ";

                    bool isSword = card.Type.ToString().StartsWith("Sword");
                    bool isArrow = card.Type == CardType.Arrow;

                    // ИМЯ КАРТЫ
                    if (row == 1 && !isSword && !isArrow)
                    {
                        string displayName = GetShortName(card.Name);
                        line = $"│{Center(displayName)}│";
                    }

                    // 4. ОТРИСОВКА
                    for (int charIndex = 0; charIndex < line.Length; charIndex++)
                    {
                        char c = line[charIndex];
                        ConsoleColor charColor;

                        // Текстура (.) и Рамки (│ ─) - цвет рамки (DarkYellow)
                        if (c == '.' || c == ':' || "┌┐└┘│─".Contains(c))
                        {
                            charColor = frameColor;
                        }
                        else
                        {
                            // АРТ ВНУТРИ: БЕЛЫЙ
                            if (card.Type == CardType.Arrow) charColor = ConsoleColor.Cyan;
                            else if (card.Type == CardType.Pelt_Golden) charColor = ConsoleColor.Yellow;
                            else if (frameColor == ConsoleColor.Gray || frameColor == ConsoleColor.DarkRed) charColor = frameColor; // Объекты однотонные
                            else charColor = ConsoleColor.White; // Все существа белые
                        }

                        // Текст имени всегда цветом рамки (чтобы читался на черном, если рамка желтая)
                        if (row == 1 && !isSword && !isArrow) charColor = frameColor;

                        Graphics.Write(cardX + charIndex, startY + row, c.ToString(), charColor, ConsoleColor.Black);
                    }

                    // 5. ИНФОРМАЦИЯ
                    if (row == 2 && CanShowCost(card)) DrawCost(card, cardX, startY + row);
                    else if (row == 3 && IsCreature(card)) DrawSigils(card, cardX, startY + row);
                    else if (row == 8 && (IsCreature(card) || card.DisplayAttack > 0 || card.Health > 0))
                        DrawStats(card, cardX, startY + row, frameColor);
                }
            }
        }

        private static void DrawStats(Card card, int x, int y, ConsoleColor frameColor)
        {
            Graphics.Write(x, y, "│", frameColor, ConsoleColor.Black);
            Graphics.Write(x + 10, y, "│", frameColor, ConsoleColor.Black);

            // Атака: Голубой меч, Синяя цифра
            Graphics.Write(x + 1, y, @"⚔", ConsoleColor.Cyan, ConsoleColor.Black);
            string atkStr = (card.DisplayAttack > 9) ? "+" : card.DisplayAttack.ToString();
            Graphics.Write(x + 3, y, atkStr, ConsoleColor.Blue, ConsoleColor.Black);

            // Здоровье: Красное сердце, Розовая цифра
            string hpStr = (card.Health > 9) ? "+" : card.Health.ToString();
            Graphics.Write(x + 8, y, hpStr, ConsoleColor.Magenta, ConsoleColor.Black);
            Graphics.Write(x + 9, y, "♥", ConsoleColor.Red, ConsoleColor.Black);

            // Врожденный сигил
            var baseDef = CardConfig.CardDefinitions.Values.FirstOrDefault(d => d.Type == card.Type);
            if (baseDef != null && baseDef.Abilities.Count > 0)
            {
                Ability native = baseDef.Abilities[0];
                Graphics.Write(x + 5, y, AbilityInfo.GetIcon(native), GetAbilityColor(native), ConsoleColor.Black);
            }
        }

        private static void DrawCost(Card card, int x, int y)
        {
            if (card.BloodCost > 0)
            {
                string drops = new string('♦', card.BloodCost);
                if (drops.Length > 4) drops = "♦4+";
                Graphics.Write(x + 10 - drops.Length, y, drops, ConsoleColor.Red, ConsoleColor.Black);
            }
            else if (card.Cost > 0)
            {
                string bones = $"{card.Cost}Y";
                Graphics.Write(x + 10 - bones.Length, y, bones, ConsoleColor.DarkYellow, ConsoleColor.Black);
            }
        }

        private static void DrawSigils(Card card, int x, int y)
        {
            var baseDef = CardConfig.CardDefinitions.Values.FirstOrDefault(d => d.Type == card.Type);
            List<Ability> baseAbilities = baseDef?.Abilities ?? new List<Ability>();
            List<Ability> added = card.Abilities.Where(a => !baseAbilities.Contains(a)).ToList();

            if (added.Count > 0) Graphics.Write(x + 1, y, AbilityInfo.GetIcon(added[0]), GetAbilityColor(added[0]), ConsoleColor.Black);
            if (added.Count > 1) Graphics.Write(x + 8, y, AbilityInfo.GetIcon(added[1]), GetAbilityColor(added[1]), ConsoleColor.Black);
        }

        private static ConsoleColor GetAbilityColor(Ability ability)
        {
            if (BattleSystem.IsTotemBattle && ability == BattleSystem.EnemyTotemAbility) return ConsoleColor.Red;

            switch (ability)
            {
                case Ability.Airborne: return ConsoleColor.Cyan;
                case Ability.Waterborne: return ConsoleColor.Blue;
                case Ability.Deathtouch:
                case Ability.TouchOfDeath: return ConsoleColor.Green;
                case Ability.Stinky: return ConsoleColor.DarkGreen;
                case Ability.MightyLeap: return ConsoleColor.Gray;
                case Ability.MadeOfStone: return ConsoleColor.Gray;
                case Ability.SharpQuills: return ConsoleColor.Gray;
                case Ability.BoneKing: return ConsoleColor.DarkYellow;
                case Ability.WorthySacrifice:
                case Ability.ManyLives: return ConsoleColor.Red;
                case Ability.Unkillable: return ConsoleColor.Magenta;
                case Ability.FrozenAway: return ConsoleColor.Cyan;
                case Ability.AntBased:
                case Ability.AntSpawner: return ConsoleColor.Red;
                case Ability.Sprinter:
                case Ability.Hefty: return ConsoleColor.Yellow;
                default: return ConsoleColor.Cyan;
            }
        }

        private static void RenderGiantMoon(Card moon, int x, int y)
        {
            string[] moonArt = new string[]
            {
                @"┌─────────────────────────────────────────────┐",
                @"│                      ЛУНА                   │",
                @"│                  ___-----___                │",
                @"│               .--           --.             │",
                @"│             ./   ()      .-.   \.           │",
                @"│            /   o    .   (   )    \          │",
                @"│           / .            '-'      \         │",
                @"│          | ()    .  O         .    |        │",
                @"│         |                           |       │",
                @"│         |    o           ()         |       │",
                @"│         |       .--.          O     |       │",
                @"│          | .   |    |              |        │",
                @"│           \    `.__.'    o   .    /         │",
                @"│            \                     /          |",
                @"│             `\  o    ()        /'           │",
                @"│               `--___     ___--'             │",
                @"│                     -----                   │",
                @"├─────────────────────────────────────────────┤",
                $@"│ АТАКА: {moon.DisplayAttack,-2} [ИММУНИТЕТ К ЯДУ/ВОНИ]  ЖИЗНЬ: {moon.Health,-2} │",
                @"└─────────────────────────────────────────────┘"
            };

            ConsoleColor color = ConsoleColor.White;
            if (moon.Health < 20) color = ConsoleColor.Red;

            for (int i = 0; i < moonArt.Length; i++)
            {
                Graphics.Write(x, y + i, moonArt[i], color, ConsoleColor.Black);
            }
        }

        private static string GetShortName(string fullName)
        {
            string upper = fullName.ToUpper();
            if (upper.Length <= 9) return upper;

            if (upper.Contains("ШКУРА КРОЛИКА")) return "ШК.КРОЛИК";
            if (upper.Contains("ШКУРА ВОЛКА")) return "ШК.ВОЛКА";
            if (upper.Contains("ЗОЛОТАЯ ШКУРА")) return "ЗОЛ.ШКУРА";
            if (upper.Contains("КРЫСИНЫЙ КОРОЛЬ")) return "КРЫС.КОР.";
            if (upper.Contains("ЧЕЛОВЕК МОТЫЛЕК")) return "МОТЫЛЕК";
            if (upper.Contains("МУРАВЬИНАЯ МАТКА")) return "МАТКА";
            if (upper.Contains("СТРАННАЯ ЛЯГУШКА")) return "СТР.ЛЯГУШ";
            if (upper.Contains("ПРЫГАЮЩАЯ ЛОВУШКА")) return "ЛОВУШКА";
            if (upper.Contains("БОГОМОЛ БОГ")) return "БОГ-БОГОМ";
            if (upper.Contains("БОГ БОГОМОЛ")) return "БОГ-БОГОМ";
            if (upper.Contains("ЗАМЕРЗШИЙ ОПОССУМ")) return "ЛЕД.ОПОС.";
            if (upper.Contains("ВЕДРО С ПРИМАНКОЙ")) return "ПРИМАНКА";
            if (upper.Contains("ЧЕРНАЯ КОЗА")) return "ЧЕРН.КОЗА";
            if (upper.Contains("ДЛИННЫЙ ОЛЕНЬ")) return "ДЛИН.ОЛЕНЬ";
            if (upper.Contains("КРОЛИЧЬЯ НОРА")) return "НОРА";
            if (upper.Contains("ГРЕМУЧАЯ ЗМЕЯ")) return "ГРЕМУЧНИК";
            if (upper.Contains("ЭКСПЕРИМЕНТ")) return "ЭКСПЕРИМ.";

            if (upper.Contains("(ЭКСП"))
            {
                string baseName = upper.Split(' ')[0];
                if (baseName.Length > 6) baseName = baseName.Substring(0, 6);
                return $"{baseName}(Э)";
            }

            return upper.Substring(0, 9);
        }

        private static bool ShouldRenderSubmerged(Card card)
        {
            if (card == BattleSystem.ActiveAttacker) return false;
            bool isEnemy = BattleSystem.EnemyBoard.Contains(card);
            bool isPlayer = BattleSystem.PlayerBoard.Contains(card);
            if (isEnemy && BattleSystem.IsPlayerAttackPhase) return true;
            if (isPlayer && BattleSystem.ActiveAttacker != null && !BattleSystem.IsPlayerAttackPhase) return true;
            return false;
        }

        private static string[] GenerateDeathCardFace(string name)
        {
            // Используем хеш имени как сид, чтобы лицо всегда было одинаковым для одного имени
            int seed = name.GetHashCode();
            Random rng = new Random(seed);

            string[] eyes = { "o o", "O O", "- -", "x x", "^ ^", "@ @" };
            string[] mouths = { "___", "---", "www", "ooo", "vvv", "..." };
            string[] extras = { "   ", "| |", "\\ /", "/ \\", "} {", "? ?" };

            string eye = eyes[rng.Next(eyes.Length)];
            string mouth = mouths[rng.Next(mouths.Length)];
            string extra = extras[rng.Next(extras.Length)];

            // Формат 4 строки внутри рамки (индексы массива арта 0-3 соответствуют строкам 3-6 карты)
            return new string[]
            {
                $@"  {extra}  ", // Лоб/Прическа
                $@"  {eye}  ", // Глаза
                $@"   {mouth[1]}   ", // Нос (берем средний символ рта для простоты или генерируем отдельно)
                $@"  {mouth}  "  // Рот
            };
        }

        private static string[] GetArtArray(Card card)
        {
            // 1. Если это Карта Смерти -> Генерируем лицо
            if (card.Type == CardType.DeathCard)
            {
                string[] face = GenerateDeathCardFace(card.Name);
                // Оборачиваем лицо в стандартный шаблон арта (4 строки + рамки)
                // Нам нужно вернуть массив строк, который вставится внутрь рамки карты.
                // Метод RenderCardRow ожидает массив размером 10 (вся карта) или берет готовый шаблон.
                // Здесь мы возвращаем только внутренность (4 строки), но структура _cardArt хранит полные карты.
                // Поэтому создадим полную структуру на лету.

                return new string[]
                {
                    @"┌─────────┐",
                    $@"│{Center(GetShortName(card.Name))}│", // Имя
                    @"│.........│",
                    $@"│{Center(face[0])}│",
                    $@"│{Center(face[1])}│",
                    $@"│   | |   │", // Шея/Тело фиксированное
                    $@"│{Center(face[3])}│",
                    @"│.........│",
                    @"│         │", // Место для статов
                    @"└─────────┘"
                };
            }

            // Если карта Крыса
            if (card.Type == CardType.PackRat) return _cardArt[CardType.PackRat];

            string upperName = card.Name.ToUpper();
            if (card.Type == CardType.StrangeLarva)
            {
                if (upperName.Contains("КУКОЛКА")) return _nameSpecificArt["КУКОЛКА"];
                if (upperName.Contains("МОТЫЛЕК")) return _cardArt[CardType.Mothman];
            }
            foreach (var kvp in _nameSpecificArt) if (upperName.Contains(kvp.Key)) return kvp.Value;
            if (_cardArt.TryGetValue(card.Type, out string[] art)) return art;
            return _cardArt[CardType.Empty];
        }

        private static bool IsSpecialCard(Card c) => c.Type.ToString().StartsWith("Sword") || c.Type.ToString().StartsWith("Place") || c.Type == CardType.Arrow || IsChoiceCard(c);
        private static bool IsChoiceCard(Card c) => c.Type.ToString().StartsWith("Choice_");
        private static bool IsCreature(Card c) => !IsSpecialCard(c) && c.Type != CardType.Empty;
        private static bool CanShowCost(Card c) => !IsSpecialCard(c) && c.Type != CardType.Empty && c.Type != CardType.Smoke;

        private static void InitializeCardArt()
        {
            string[] C(string name, string l1, string l2, string l3, string l4) => new string[] {
                TopFrame, $@"│{Center(name)}│", DottedLine, $@"│{Center(l1)}│", $@"│{Center(l2)}│", $@"│{Center(l3)}│", $@"│{Center(l4)}│", DottedLine, EmptyLine, BottomFrame
            };

            _cardArt[CardType.Empty] = ArtEmptySlot;

            _cardArt[CardType.Arrow] = new string[] {
                TopFrame, @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│\───────/│", @"│ \     / │", @"│  \   /  │", @"│   \_/   │", BottomFrame
            };

            string[] Ch(string s) => new string[] { TopFrame, EmptyLine, @"│    ^    │", $@"│   {s}   │", @"│   \_/   │", EmptyLine, @"│  ЦЕНА   │", EmptyLine, EmptyLine, BottomFrame };
            _cardArt[CardType.Choice_Cost_1] = Ch("♦");
            _cardArt[CardType.Choice_Cost_2] = Ch("♦♦");
            _cardArt[CardType.Choice_Cost_3] = Ch("♦3");
            _cardArt[CardType.Choice_Cost_Bone] = new string[] { TopFrame, EmptyLine, @"│  _   _  │", @"│ ( )_( ) │", @"│  \___/  │", EmptyLine, @"│  КОСТИ  │", EmptyLine, EmptyLine, BottomFrame };

            _cardArt[CardType.Wolf] = C("ВОЛК", @"|\_____/|", @"|)     (|", @" \ o o / ", @"  \_0_/  ");
            _cardArt[CardType.miniWolf] = C("ВОЛЧОНОК", @" |\___/| ", @" |)o o(| ", @"  \_0_/  ", @"         ");
            _cardArt[CardType.cayote] = C("КОЙОТ", @"         ", @"  /\_/\  ", @"  (o o)  ", @" (--Y--) ");
            _cardArt[CardType.Bloodhound] = C("ГОНЧАЯ", @"  ,      ", @"  |`-.__ ", @"  / ' _/ ", @" ****`   ");
            _nameSpecificArt["ВОЖАК"] = C("ВОЖАК", @"    ^    ", @"  / o \  ", @" ( \_/ ) ", @" / / \ \ ");

            _cardArt[CardType.Stinkbug] = C("КЛОП", @"         ", @"  \___/  ", @"  (o_o)  ", @" //| |\\ ");
            _cardArt[CardType.Ant] = C("МУРАВЕЙ", @"      _  ", @" ,()-(_> ", @"  '//'\  ", @"         ");
            _nameSpecificArt["МАТКА"] = C("МАТКА", @"   _W_   ", @" \(* *)/ ", @"  (( ))  ", @"   ^ ^   ");
            _cardArt[CardType.Bee] = C("ПЧЕЛА", @"    __   ", @"   /_/_  ", @"=O(_)))) ", @"   \_\   ");
            _cardArt[CardType.Mantis] = C("БОГОМОЛ", @" ∩     ∩ ", @"| \ o / |", @"  -|0|-  ", @"  /|0|\  ");
            _cardArt[CardType.Cockroach] = C("ТАРАКАН", @"_. /^\ ._", @"  \| |/  ", @"_./| |\_.", @"_./\./\_.");

            _cardArt[CardType.StrangeLarva] = C("ЛИЧИНКА", @"         ", @"   ,     ", @"  (II)   ", @"   ''    ");
            _cardArt[CardType.Mothman] = C("МОТЫЛЕК", @"  \O_O/  ", @"  //|\\  ", @" // | \\ ", @"   / \   ");
            _nameSpecificArt["КУКОЛКА"] = C("КУКОЛКА", @"    |    ", @"   ( )   ", @"  (   )  ", @"   ( )   ");

            _cardArt[CardType.Sparrow] = C("ВОРОБЕЙ", @"   ,_    ", @"  >' )   ", @"  ( ( \  ", @"   ''|\  ");
            _cardArt[CardType.Raven] = C("ВОРОН", @"   ___   ", @" <(o )___", @"  ( ._> /", @"   '---' ");
            _cardArt[CardType.Kingfisher] = C("ЗИМОРОДОК", @"   _     ", @" <(o)    ", @"   ( \   ", @" ~~ ~ ~~ ");
            _cardArt[CardType.Magpie] = C("СОРОКА", @"   _  __ ", @" <(0)/ _\", @"   ( \/  ", @"    ''   ");
            _nameSpecificArt["ГРИФ"] = C("ГРИФ", @"   ___   ", @"  (v_ )> ", @"  /   \  ", @"   ^ ^   ");

            _cardArt[CardType.Bullfrog] = C("ЛЯГУШКА", @"   0 0   ", @"  (---)  ", @" ( | | ) ", @" ^^~ ~^^ ");
            _cardArt[CardType.StrangeFrog] = C("ЛЯГУШКА", @"   \ /   ", @"  [---]  ", @" [ | | ] ", @" ^^~ ~^^ ");
            _cardArt[CardType.LeapingTrap] = C("ЛОВУШКА", @"  \ | /  ", @"  ^^^^^  ", @"  |___|  ", @"         ");
            _cardArt[CardType.Geck] = C("ГЕККОН", @"   __  _ ", @"  (' \ \\", @" _ \ \\//", @" \\/\ \\ ");
            _cardArt[CardType.Adder] = C("ГАДЮКА", @"         ", @"  ___   /", @" ('')\_//", @"  ^  \_/ ");
            _cardArt[CardType.Reptile] = C("СЦИНК", @"         ", @"  _/~_   ", @" (o_o )  ", @"  \=\_>  ");
            _cardArt[CardType.Turtle] = C("ЧЕРЕПАХА", @"       _ ", @"   .-./*)", @" _/___\/", @"   U U   ");
            _cardArt[CardType.Ouroboros] = C("УРОБОРОС", @"   __  , ", @"  (' \ \ ", @"   \ \\/ ", @" '\/\ \\ ");
            _nameSpecificArt["ГРЕМУЧНИК"] = C("ГРЕМУЧНИК", @"   _     ", @"  (')__  ", @" </////==", @"    ~    ");

            _cardArt[CardType.Elk] = C("ОЛЕНЬ", @" ╚_Y_Y_╝ ", @"  (o o)  ", @"   \ /   ", @"   | |   ");
            _nameSpecificArt["ДЕТЕНЫШ"] = C("ДЕТЕНЫШ", @"   y y   ", @"  (o o)  ", @"   \ /   ", @"   | |   ");
            _cardArt[CardType.MooseBuck] = C("ЛОСЬ", @" \_Y_Y_/ ", @"  (o o)  ", @"   \ /   ", @"   dVb   ");
            _cardArt[CardType.Pronghorn] = C("ВИЛОРОГ", @" (_____) ", @"  (o o)  ", @"   \ /   ", @"   | |   ");
            _cardArt[CardType.BlackGoat] = C("КОЗА", @"  _   _  ", @" (_)-(_) ", @"  (o o)  ", @"   \_/   ");

            _cardArt[CardType.Mule] = C("МУЛ", @"  __//   ", @"_/  o \  ", @"   ___ \ ", @"__/   \_o");
            _cardArt[CardType.Squirrel] = C("БЕЛКА", @" _  (\_  ", @"( \ ( '> ", @" ) \/ )= ", @"(_(_ )_  ");
            _cardArt[CardType.Ermine] = C("ГОРНОСТАЙ", @"         ", @" |\---/| ", @" | -_- | ", @"  \_^_/  ");
            _cardArt[CardType.Rabbit] = C("КРОЛИК", @"    //   ", @"   ('>   ", @"   /rr   ", @"  *\))_  ");
            _cardArt[CardType.Cat] = C("КОШКА", @" \    /\ ", @"  )  ( ')", @" (  /  ) ", @"  \(__)| ");
            _cardArt[CardType.RatKing] = C("КРЫС.КОР.", @"    W    ", @"   (oo)  ", @"  /(__)\ ", @"  \====/ ");
            _cardArt[CardType.FieldMice] = C("МЫШИ", @"    __   ", @"  <8__)~~", @"   __    ", @"~~(  8>  ");
            _cardArt[CardType.Opossum] = C("ОПОССУМ", @" ()._.() ", @" | \ / | ", @" \.0 0./ ", @"   \o/   ");
            _cardArt[CardType.Beaver] = C("БОБР", @"   .-.   ", @"  (oo )  ", @"  /   \##", @" ('___') ");
            _cardArt[CardType.Porcupine] = C("ДИКОБРАЗ", @"  .\_\   ", @" \/ o \  ", @"\/   __o ", @"\---/    ");
            _cardArt[CardType.Mole] = C("КРОТ", @"   ___   ", @"  /   \  ", @" ( (*) ) ", @"''/   \''");
            _cardArt[CardType.Bat] = C("ЛЕТ.МЫШЬ", @"   ,_,   ", @" /-) (-\ ", @"/-_\_/_-\", @"    ^    ");
            _cardArt[CardType.Grizzly] = C("ГРИЗЛИ", @"/|-'''-|\", @"| 0} {0 |", @" \_\Y/_/ ", @"  `---`  ");
            _cardArt[CardType.Shark] = C("АКУЛА", @"         ", @"         ", @"  |\_    ", @"_-|  \-._");
            _cardArt[CardType.Amalgam] = C("АМАЛЬГАМА", @" ( )_( ) ", @"  / ? \  ", @" ( # # ) ", @"  \_W_/  ");
            _cardArt[CardType.Urayuli] = C("УРАЮЛИ", @"  /\_/\  ", @" ( O O ) ", @"  \ _ /  ", @"  /| |\  ");

            _cardArt[CardType.MantisGod] = C("БОГ-БОГОМ", @"         ", @" ∩-\ /-∩ ", @"∩  | |  ∩", @" \| o |/ ");
            _nameSpecificArt["КРОТОЧЕЛ"] = C("КРОТОЧЕЛ", @"   ,,,   ", @"  (o-o)  ", @" /| | |\ ", @"   d b   ");

            _cardArt[CardType.Smoke] = C("ДЫМ", @"    (    ", @"   ) )   ", @"  ( (    ", @"   ) )   ");
            _cardArt[CardType.Boulder] = C("БУЛЫЖНИК", @" ___     ", @"|___\_   ", @"|_____\_ ", @"|_______\");
            _nameSpecificArt["ЕЛь"] = C("ЕЛЬ", @"    ^    ", @"   / \   ", @"  /   \  ", @"  /___\  ");
            _cardArt[CardType.BaitBucket] = C("ПРИМАНКА", @"  .---.  ", @" |_____| ", @" |РЫБА | ", @" |_____| ");
            _cardArt[CardType.FrozenOpossum] = C("ЛЕД.ОПОС.", @"  *   *  ", @" * (v) * ", @"* /---\ *", @"  *   *  ");
            _cardArt[CardType.Warren] = C("НОРА", @"         ", @"   _.._  ", @"_./|__|\.", @"         ");
            _cardArt[CardType.Chime] = C("ЗВОНОК", @"   _n_   ", @"  / _ \\ ", @" ( (_) ) ", @"  \___/  ");
            _nameSpecificArt["ЗОЛОТО"] = C("ЗОЛОТО", @"         ", @"   $$$   ", @" _/$--\  ", @"/$-/\$_\_");
            _nameSpecificArt["ПЛОТИНА"] = C("ПЛОТИНА", @" /////// ", @"///////// ", @" /////// ", @"///////// ");
            _cardArt[CardType.Tail] = C("ХВОСТ", @"         ", @"    /    ", @"   (     ", @"    \__  ");

            _cardArt[CardType.Pelt_Rabbit] = C("ШК.КРОЛИК", @"   __    ", @"  /  \   ", @" ( zZ )  ", @"  \__/   ");
            _cardArt[CardType.Pelt_Wolf] = C("ШК. ВОЛКА", @"  _  _   ", @" / \/ \  ", @" |    |  ", @" \_/\_/  ");
            _cardArt[CardType.Pelt_Golden] = C("ЗОЛ.ШКУРА", @"  mmmm   ", @" (@@@@)  ", @" (@@@@)  ", @"  ~~~~   ");
            _cardArt[CardType.Useless] = C("ШКУРА", @"         ", @"  ~ ~    ", @" (   )   ", @"  \_/    ");

            _cardArt[CardType.Sword_1] = new string[] { TopFrame, @"│   / \   │", @"│  /   \  │", @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│ -│___│- │", @"│   │ │   │", @"│   │ │   │", BottomFrame };
            _cardArt[CardType.Sword_2] = new string[] { @"┌   / \   ┐", @"│  /   \  │", @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│ -│___│- │", @"│   │ │   │", @"│   │ │   │", @"│   (*)   │", BottomFrame };
            _cardArt[CardType.Sword_1_Down] = new string[] { @"│   (*)   │", @"│   │ │   │", @"│   │ │   │", @"│  _│ │_  │", @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│  \   /  │", @"│   \ /   │", BottomFrame };
            _cardArt[CardType.Sword_2_Down] = new string[] { TopFrame, @"│   (*)   │", @"│   │ │   │", @"│  _│ │_  │", @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│  │   │  │", @"│  \   /  │", @"│   \ /   │" };
            _cardArt[CardType.Stump] = C("ПЕНЬ", @"         ", @" │\_  /│ ", @" │  \/ │ ", @" │_____\ ");
            _nameSpecificArt["ПЕНЬ"] = _cardArt[CardType.Stump];
            _nameSpecificArt["ЗВОНАРЬ"] = C("ЗВОНАРЬ", @"   (o)   ", @"  / | \  ", @"   / \   ", @" 🔔      ");
            _cardArt[CardType.Unknown] = _nameSpecificArt["ЗВОНАРЬ"];
            _cardArt[CardType.PackRat] = C("КРЫСА", @"   _  _  ", @"  (o)(o) ", @"  /    \ ", @" (______)");
        }

        private static string Center(string text, int width = 9)
        {
            if (string.IsNullOrEmpty(text)) return new string(' ', width);
            if (text.Length > width) return text.Substring(0, width);
            int leftPad = (width - text.Length) / 2;
            int rightPad = width - text.Length - leftPad;
            return new string(' ', leftPad) + text + new string(' ', rightPad);
        }
    }
}