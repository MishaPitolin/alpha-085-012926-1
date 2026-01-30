using alpha_073_011626;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public class BattleSystem
    {
        public static int LastPlayedSlot = -1;
        public static Card ActiveAttacker = null;
        public static bool IsPlayerAttackPhase = false;
        public static bool PhaseTransitionOccurred = false;
        public static bool IsBattleOver = false;
        public static bool SkipEnemyTurn = false;
        public static int Squirrels = 10;
        public static Card[] PlayerBoard = new Card[4];
        public static Card[] EnemyBoard = new Card[4];
        public static Card[] EnemyQueue = new Card[4];
        public static List<Card> LeshyHand = new List<Card>();
        public static Game.Deck CurrentDeck;
        public static Game.Deck EnemyDeck;
        public static Tribe EnemyTotemTribe = Tribe.None;
        public static Ability EnemyTotemAbility = Ability.None;
        public static bool IsTotemBattle => EnemyTotemTribe != Tribe.None;
        public static HashSet<Ability> ExplainedSigils = new HashSet<Ability>();
        private const int PROMPT_Y = 34;
        private const int HAND_Y = 36;
        private const int MESSAGE_Y = 48;
        private static readonly HashSet<CardType> UnsacrificableTypes = new HashSet<CardType>
        {
            CardType.Pelt_Rabbit,
            CardType.Pelt_Wolf,
            CardType.Pelt_Golden,
            CardType.Useless,
            CardType.Boulder,
            CardType.Stump,
            CardType.GoldNugget,
            CardType.BaitBucket,
            CardType.Chime,
            CardType.Tail,
            CardType.FrozenOpossum,
            CardType.LeapingTrap,
            CardType.StrangeFrog
        };
        private static readonly string[] UnsacrificableNames =
        {
            "ШКУРА",
            "ПЛОТИНА",
            "ПЕНЬ",
            "БУЛЫЖНИК",
            "ЗОЛОТО",
            "КОЛОКОЛЬЧИК",
            "ХВОСТ",
            "ЛОВУШКА",
            "ЛОВУШКА",
            "ЛЯГУШКА"
        };
        public static bool IsStarvationMode = false;

        public static void StartBattle(MapNodeType type, int yLevel = -1)
        {
            InitializeBattle(type, yLevel);

            Game.PlayerArm.Cards.Clear();
            Game.PlayerArm.Draw("белка");
            for (int i = 0; i < 3; i++)
                DrawFromDeck(false);

            if (type == MapNodeType.Boss)
            {
                if (Game.PlayerLives > 1)
                {
                    Render();
                    Thread.Sleep(500);
                    Dialog_system.DialogueSystem.PrintDialogue("Для битвы с боссом... я погашу одну свечу.");
                    Game.AnimateCandleLoss(false);
                    Game.PlayerLives = 1;
                }
                else
                {
                    Game.PlayerLives = 1;
                }
                Render();
            }

            // --- ИСПРАВЛЕНО: ЛОГИКА 8 МЕДВЕДЕЙ ---
            // Срабатывает только если игрок ни разу не умирал (StoryDeaths == 0)
            if (Game.StoryDeaths == 0)
            {
                // Случай 1: Туториал (Лес), прошел слишком далеко (yLevel > 4)
                if (Game.IsTutorial && Game.CurrentBiome == BiomeType.Forest && yLevel > 4)
                {
                    SpawnEightBears();
                }
                // Случай 2: Босс Рыбак (Болота), если дошел до него без смертей
                else if (type == MapNodeType.Boss && Game.CurrentBiome == BiomeType.Wetlands)
                {
                    SpawnEightBears();
                }
            }
            // -------------------------------------

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            CheckNewSigils();

            bool firstTurn = true;
            int turnCount = 0;

            while (!IsBattleOver)
            {
                turnCount++;
                SkipEnemyTurn = false;

                Render();

                if (!firstTurn)
                {
                    PlayerTurn_Draw();
                    Render();
                }
                else
                {
                    firstTurn = false;
                }

                if (IsBattleOver)
                    break;

                PlayerTurn_Play();
                SigilLogic.UpdateBoardStats(PlayerBoard, EnemyBoard);
                Render();

                if (CheckEndGame())
                    break;
                if (CheckPhaseTransition())
                    continue;

                CheckNewSigils();

                // ФАЗА АТАКИ ИГРОКА
                CombatPhase(true);

                // ИСПРАВЛЕНО: Проверка конца игры теперь здесь, ПОСЛЕ того как все ударили
                if (CheckEndGame())
                    break;
                if (CheckPhaseTransition())
                {
                    Render();
                    continue;
                }

                SigilSystem.ResolveEndOfTurn(PlayerBoard, true);
                SigilLogic.UpdateBoardStats(PlayerBoard, EnemyBoard);
                Render();

                // Еще одна проверка, если кто-то умер от эффектов конца хода
                if (CheckEndGame())
                    break;
                if (CheckPhaseTransition())
                    continue;

                if (LeshyAI_MoveQueueToBoard())
                {
                    Render();
                    CheckNewSigils();
                    Thread.Sleep(500);
                }

                if (!SkipEnemyTurn)
                {
                    CombatPhase(false); // Атака врага
                    if (CheckEndGame())
                        break;
                    if (CheckPhaseTransition())
                        continue;

                    SigilSystem.ResolveEndOfTurn(EnemyBoard, false);
                    SigilLogic.UpdateBoardStats(PlayerBoard, EnemyBoard);
                    Render();
                }
                else
                {
                    ShowMessage("Враг пропускает ход!");
                }

                if (!IsBattleOver)
                    LeshyAI_TurnLogic(turnCount, type);
            }

            Game.GlobalThemeColor = GameConfig.Colors.ThemeBase;
            EnemyTotemTribe = Tribe.None;
            EnemyTotemAbility = Ability.None;
            Dialog_system.CurrentFace = FaceType.Leshy;
        }

        public static void CombatPhase(bool playerAttack)
        {
            IsPlayerAttackPhase = playerAttack;
            var attackers = playerAttack ? PlayerBoard : EnemyBoard;
            var defenders = playerAttack ? EnemyBoard : PlayerBoard;

            SigilLogic.UpdateBoardStats(PlayerBoard, EnemyBoard);

            for (int i = 0; i < 4; i++)
            {
                Card attacker = attackers[i];
                if (attacker.IsEmpty || attacker.DisplayAttack == 0)
                    continue;

                List<int> targets = SigilSystem.GetAttackTargets(attacker, i);
                ActiveAttacker = attacker;
                Render();

                foreach (int slot in targets)
                {
                    if (slot < 0 || slot > 3)
                        continue;

                    if (!attacker.HasAbility(Ability.Airborne))
                        SigilSystem.CheckDefenderMove(slot, defenders);

                    if (attacker.Type == CardType.TheMoon && i > 0)
                        continue;

                    PerformAttackAnimation(i, playerAttack);

                    CombatEngine.ResolveAttack(attacker, slot, playerAttack, defenders);

                    if (attacker.DisplayAttack > 0)
                        Render();
                    if (attackers[i].IsEmpty)
                        break;

                    // ИСПРАВЛЕНО: Убрана мгновенная проверка победы (CheckEndGame)
                    // Мы проверяем только PhaseTransition (для боссов) и смерть от шипов
                    if (PhaseTransitionOccurred)
                        return;
                }

                ActiveAttacker = null;
                Render();
            }

            IsPlayerAttackPhase = false;
        }

        public static void InitializeBattle(MapNodeType type, int yLevel = -1)
        {
            IsStarvationMode = false;

            for (int i = 0; i < 4; i++)
            {
                PlayerBoard[i] = Card.CreateEmpty();
                EnemyBoard[i] = Card.CreateEmpty();
                EnemyQueue[i] = Card.CreateEmpty();
            }

            if (type == MapNodeType.Boss)
            {
                if (Game.CurrentBiome == BiomeType.Forest)
                    Game.GlobalThemeColor = GameConfig.Colors.ThemeProspector;
                else if (Game.CurrentBiome == BiomeType.Wetlands)
                    Game.GlobalThemeColor = GameConfig.Colors.ThemeAngler;
                else if (Game.CurrentBiome == BiomeType.Snow)
                    Game.GlobalThemeColor = GameConfig.Colors.ThemeTrapper;
                else if (Game.CurrentBiome == BiomeType.Final)
                    Game.GlobalThemeColor = GameConfig.Colors.ThemeLeshy;
            }
            else if (type == MapNodeType.EliteBattle)
            {
                Game.GlobalThemeColor = GameConfig.Colors.ThemeElite;
            }
            else
            {
                Game.GlobalThemeColor = GameConfig.Colors.ThemeBase;
            }

            GenerateRandomObstacles(type);

            ScaleSystem.Reset();
            Game.Bones = Game.HasBoneLordBoon ? 1 : 0;
            Squirrels = GameConfig.Balance.SquirrelsPerBattle;
            IsBattleOver = false;
            LastPlayedSlot = -1;
            ActiveAttacker = null;
            IsPlayerAttackPhase = false;
            PhaseTransitionOccurred = false;
            CurrentDeck = new Game.Deck(Game.RunDeck);
            LeshyHand.Clear();
            Dialog_system.CurrentFace = FaceType.Leshy;

            if (type == MapNodeType.Boss)
                Game.BossLives = (Game.CurrentBiome == BiomeType.Final)
                    ? GameConfig.Balance.BossLivesFinal
                    : GameConfig.Balance.BossLivesNormal;
            else
                Game.BossLives = 0;

            if (!Game.IsTutorial)
            {
                EnemyTotemTribe = Tribe.None;
                EnemyTotemAbility = Ability.None;
            }
            if (type == MapNodeType.Boss)
                TalkingCardSystem.ReactToBossStart(Dialog_system.CurrentFace);

            SetupEnemies(type, yLevel);
        }

        private static bool CheckPhaseTransition()
        {
            if (PhaseTransitionOccurred)
            {
                PhaseTransitionOccurred = false;
                return true;
            }
            return false;
        }

        private static void GenerateRandomObstacles(MapNodeType type)
        {
            if (type == MapNodeType.Boss)
                return;

            Random r = new Random();
            int count = r.Next(1, 4);
            List<int> availableSlots = new List<int> { 0, 1, 2, 3 };
            availableSlots = availableSlots.OrderBy(x => r.Next()).ToList();

            for (int i = 0; i < count; i++)
            {
                int slotIndex = availableSlots[i];
                bool isPlayerSide = r.Next(2) == 0;
                string obstacleName = r.Next(2) == 0 ? "булыжник" : "пень";
                if (isPlayerSide)
                    PlayerBoard[slotIndex] = Card.CreateFromName(obstacleName);
                else
                    EnemyBoard[slotIndex] = Card.CreateFromName(obstacleName);
            }
        }

        private static bool CheckEndGame()
        {
            if (IsBattleOver)
                return true;

            if (ScaleSystem.Balance >= 5)
            {
                if (Game.BossLives > 0)
                {
                    HandleBossPhaseTransition();
                    if (Game.BossLives > 0)
                        return false;
                }

                int excess = ScaleSystem.Balance - 5;
                if (excess > 0)
                    Game.Teeth += excess;

                TalkingCardSystem.OnBattleWon();
                ShowMessage("ПОБЕДА!");
                IsBattleOver = true;
                return true;
            }

            if (ScaleSystem.Balance <= -5)
            {
                if (Game.IsTutorial && Game.StoryDeaths == 0 && TrainingGame.IsScriptedEncounter)
                {
                    IsBattleOver = true;
                    TrainingGame.HandleTutorialDeath();
                    return true;
                }

                Game.AnimateCandleLoss(false);
                Game.PlayerLives--;
                if (Game.PlayerLives <= 0)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Свет погас.");
                    DeathCardCreationScreen.Run();
                    IsBattleOver = true;
                    return true;
                }
                else
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Одна свеча погасла...");
                    Dialog_system.DialogueSystem.PrintDialogue("Погаснут обе и я заберу твою душу...");
                    Dialog_system.DialogueSystem.PrintDialogue("Но сейчас я позволю... продолжить тебе путь.");
                    IsBattleOver = true;
                    return true;
                }
            }

            return false;
        }

        private static void HandleBossPhaseTransition()
        {
            Game.AnimateCandleLoss(true);
            Game.BossLives--;
            if (Game.BossLives > 0)
            {
                ScaleSystem.Reset();
                PhaseTransitionOccurred = true;

                if (Game.CurrentBiome == BiomeType.Final)
                {
                    if (Game.BossLives == 2)
                    {
                        Game.GlobalThemeColor = GameConfig.Colors.ThemeProspector;
                        Dialog_system.DialogueSystem.PrintDialogue("Вторая свеча... Пришло время воспоминаний.");
                        ShowMessage("ФАЗА 2: СМЕРТЬ");

                        for (int i = 0; i < 4; i++)
                        {
                            EnemyBoard[i] = Card.CreateEmpty();
                            EnemyQueue[i] = Card.CreateEmpty();
                        }

                        Render();
                        Thread.Sleep(500);

                        List<Card> deathCards = new List<Card>();
                        foreach (var def in SaveSystem.PlayerDeathCards)
                        {
                            Card c = new Card(def.Type, def.Name, def.Attack, def.Health, def.Cost, def.BloodCost, def.Abilities, def.Tribe, def.Rarity);
                            deathCards.Add(c);
                        }
                        while (deathCards.Count < 3)
                        {
                            deathCards.Add(DeathCardGenerator.Generate());
                        }

                        Dialog_system.DialogueSystem.PrintDialogue("Узнаешь их? Мои любимцы.");
                        for (int i = 0; i < 3; i++)
                        {
                            if (i < deathCards.Count)
                                EnemyQueue[i] = deathCards[i];
                        }
                        EnemyQueue[3] = Card.CreateFromName("елка");
                    }
                    else if (Game.BossLives == 1)
                    {
                        Game.GlobalThemeColor = GameConfig.Colors.ThemeLeshy;
                        Dialog_system.DialogueSystem.PrintDialogue("Великолепно.");
                        Thread.Sleep(500);
                        Dialog_system.DialogueSystem.PrintDialogue("Больше никаких масок. Никаких игр.");
                        ShowMessage("ФАЗА 3: ЛУНА");

                        for (int i = 0; i < 4; i++)
                        {
                            EnemyBoard[i] = Card.CreateEmpty();
                            EnemyQueue[i] = Card.CreateEmpty();
                        }
                        EnemyDeck = new Game.Deck(new List<string>());

                        Render();
                        Thread.Sleep(1000);

                        Dialog_system.DialogueSystem.PrintDialogue("Я призываю ЛУНУ.");
                        Card moon = Card.CreateFromName("луна");
                        for (int i = 0; i < 4; i++)
                        {
                            EnemyQueue[i] = moon;
                            EnemyBoard[i] = moon;
                        }
                        Render();
                    }

                    return;
                }

                if (Dialog_system.CurrentFace == FaceType.Prospector)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("ЗОЛОТО!");
                    ShowMessage("*УДАР КИРКОЙ*");
                    for (int i = 0; i < 4; i++)
                    {
                        if (!PlayerBoard[i].IsEmpty)
                        {
                            SigilLogic.OnCardDie(PlayerBoard[i], i, true);
                            PlayerBoard[i] = Card.CreateFromName("золото");
                        }
                    }
                    if (EnemyQueue[2].IsEmpty && EnemyBoard[2].IsEmpty)
                        EnemyQueue[2] = Card.CreateFromName("ищейка");
                }
                else if (Dialog_system.CurrentFace == FaceType.Angler)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Свежая наживка...");
                    ShowMessage("*ОЧИСТКА*");
                    for (int i = 0; i < 4; i++)
                    {
                        EnemyBoard[i] = Card.CreateEmpty();
                        EnemyQueue[i] = Card.CreateEmpty();
                    }
                    Render();
                    Thread.Sleep(500);
                    ShowMessage("*ВЕДРА*");
                    bool spawned = false;
                    for (int i = 0; i < 4; i++)
                        if (!PlayerBoard[i].IsEmpty)
                        {
                            EnemyBoard[i] = Card.CreateFromName("ведро с приманкой");
                            spawned = true;
                        }
                    if (!spawned)
                        Dialog_system.DialogueSystem.PrintDialogue("Рыбы нет... Я подожду.");
                }
                else if (Dialog_system.CurrentFace == FaceType.Trapper)
                {
                    SetupBoss_TraderPhase();
                }
                Render();
            }
        }

        private static void SetupBoss_TraderPhase()
        {
            Dialog_system.CurrentFace = FaceType.Trader;
            Render();
            Dialog_system.DialogueSystem.PrintDialogue("Отличный улов... Давай меняться.");
            ShowMessage("*ОЧИСТКА*");

            for (int i = 0; i < 4; i++)
            {
                if (!EnemyBoard[i].IsEmpty)
                    SigilLogic.OnCardDie(EnemyBoard[i], i, false);
                EnemyBoard[i] = Card.CreateEmpty();
                EnemyQueue[i] = Card.CreateEmpty();
            }

            Render();
            Thread.Sleep(500);
            Dialog_system.DialogueSystem.PrintDialogue("Держи. За твое упорство.");
            Game.PlayerArm.Draw("шкура волка");
            Render();
            Thread.Sleep(800);
            ShowMessage("*ТОВАРЫ*");

            string[] pool =
            {
                "волк",
                "гризли",
                "акула",
                "ворон",
                "гремучая змея",
                "лось",
                "олень",
                "летучая мышь"
            };
            Ability[] extraSigils =
            {
                Ability.DoubleStrike,
                Ability.Airborne,
                Ability.Deathtouch,
                Ability.MightyLeap,
                Ability.BifurcatedStrike,
                Ability.SharpQuills
            };

            Random r = new Random();
            for (int i = 0; i < 4; i++)
            {
                Card c1 = Card.CreateFromName(pool[r.Next(pool.Length)]);
                Ability a1 = extraSigils[r.Next(extraSigils.Length)];
                if (!c1.Abilities.Contains(a1))
                    c1.Abilities.Add(a1);
                EnemyBoard[i] = c1;

                Card c2 = Card.CreateFromName(pool[r.Next(pool.Length)]);
                Ability a2 = extraSigils[r.Next(extraSigils.Length)];
                if (!c2.Abilities.Contains(a2))
                    c2.Abilities.Add(a2);
                EnemyQueue[i] = c2;
            }

            Render();
            ExecuteBossTrade();
        }

        private static void ExecuteBossTrade()
        {
            Dialog_system.DialogueSystem.PrintDialogue("Выбирай карты. 1 шкура = 1 карта.");
            while (true)
            {
                var pelt = Game.PlayerArm.Cards.FirstOrDefault(x => x.Name.ToUpper().Contains("ШКУРА"));
                if (pelt == null)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("У тебя больше нет шкур. Бой продолжается.");
                    break;
                }
                var selection = InputSystem.SelectEnemyCardForTrade();
                if (selection == null)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Закончил выбор? Хорошо.");
                    break;
                }
                int row = selection.Value.row;
                int col = selection.Value.col;
                Card targetCard = (row == 0) ? EnemyQueue[col] : EnemyBoard[col];
                if (targetCard.IsEmpty)
                {
                    ShowMessage("ТАМ ПУСТО!");
                    continue;
                }
                Game.PlayerArm.Cards.Remove(pelt);
                Game.PlayerArm.Cards.Add(targetCard);
                if (row == 0)
                    EnemyQueue[col] = Card.CreateEmpty();
                else
                    EnemyBoard[col] = Card.CreateEmpty();

                ShowMessage($"КУПЛЕНО: {targetCard.Name.ToUpper()}");
                Render();
                Thread.Sleep(500);
            }

            EnemyDeck = new Game.Deck(new List<string>());
        }

        public static void PlayerTurn_Draw()
        {
            bool canDrawSquirrel = Squirrels > 0;
            bool canDrawDeck = CurrentDeck != null && CurrentDeck.Count > 0;

            if (!canDrawSquirrel && !canDrawDeck)
            {
                if (!IsStarvationMode)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Карты кончились. Наступает Голод...");
                    IsStarvationMode = true; // Активируем режим
                }
                else
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Голод усиливается.");
                }
                // УБРАЛИ: ScaleSystem.AddDamage(1, false);
                return;
            }

            if (!canDrawSquirrel && !canDrawDeck)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Голод... У тебя нет карт.");
                ShowMessage("ГОЛОД: УРОН");
                ScaleSystem.AddDamage(1, false);
                CheckEndGame();
                return;
            }

            int clearWidth = Layout.RightZoneX - Layout.BoardX;
            Layout.ClearArea(Layout.BoardX, PROMPT_Y - 1, clearWidth, 2);

            bool chosen = false;
            int selection = 0;

            if (!canDrawSquirrel)
                selection = 1;

            int arrowX = Layout.RightZoneX - 3;
            int squirrelArrowY = 17;
            int deckArrowY = 29;

            while (!chosen)
            {
                Render();
                Layout.WriteAt(
                    Layout.BoardX,
                    PROMPT_Y,
                    "ВАШ ХОД: Выберите карту (↑ ↓ и ENTER)"
                );

                if (selection == 0)
                    Layout.WriteAt(arrowX, squirrelArrowY, "-►", ConsoleColor.Cyan);
                else
                    Layout.WriteAt(arrowX, deckArrowY, "-►", ConsoleColor.Cyan);

                Graphics.Display();

                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selection = 0;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selection = 1;
                }
                else if (key == ConsoleKey.Enter)
                {
                    if (selection == 0)
                    {
                        if (canDrawSquirrel)
                        {
                            Game.PlayerArm.Draw("белка");
                            Squirrels--;
                            chosen = true;
                        }
                        else
                        {
                            ShowMessage("Белки кончились!");
                        }
                    }
                    else
                    {
                        if (canDrawDeck)
                        {
                            DrawFromDeck(true);
                            chosen = true;
                        }
                        else
                        {
                            ShowMessage("Колода пуста!");
                        }
                    }
                }
            }

            Layout.ClearArea(Layout.BoardX, PROMPT_Y, clearWidth, 1);
        }

        public static void PlayerTurn_Play()
        {
            bool turnEnded = false;
            int handCursor = 0;
            SigilLogic.UpdateBoardStats(PlayerBoard, EnemyBoard);
            Render(-1, handCursor);
            while (!turnEnded)
            {
                Layout.ClearArea(Layout.BoardX, PROMPT_Y, 60, 1);
                Layout.WriteAt(Layout.BoardX, PROMPT_Y, $"[TAB] Звонок | [ENTER] Карта | [I] Предметы");
                Render(-1, handCursor);
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow)
                {
                    handCursor--;
                    if (handCursor < 0)
                        handCursor = Game.PlayerArm.Cards.Count - 1;
                }
                else if (key == ConsoleKey.RightArrow)
                {
                    handCursor++;
                    if (handCursor >= Game.PlayerArm.Cards.Count)
                        handCursor = 0;
                }
                else if (key == ConsoleKey.Tab)
                {
                    turnEnded = true;
                }
                else if (key == ConsoleKey.I)
                {
                    if (Game.Items.Count == 0)
                    {
                        ShowMessage("Рюкзак пуст!");
                        continue;
                    }
                    int itemIndex = InputSystem.SelectItem();
                    if (itemIndex != -1)
                    {
                        ItemType usedItem = Game.Items[itemIndex];
                        ItemData.Use(usedItem);
                        Game.Items.RemoveAt(itemIndex);
                        Render();
                    }
                }
                else if (key == ConsoleKey.Enter && Game.PlayerArm.Cards.Count > 0)
                {
                    bool played = TryPlayCard(handCursor);
                    if (played)
                    {
                        if (handCursor >= Game.PlayerArm.Cards.Count)
                            handCursor = Math.Max(0, Game.PlayerArm.Cards.Count - 1);
                    }
                    SigilLogic.UpdateBoardStats(PlayerBoard, EnemyBoard);
                    Render(-1, handCursor);
                }
            }
        }

        public static bool TryPlayCard(int handIndex)
        {
            if (handIndex < 0 || handIndex >= Game.PlayerArm.Cards.Count)
                return false;

            Card card = Game.PlayerArm.Cards[handIndex];

            if (card.Cost > Game.Bones)
            {
                ShowMessage($"Нужно костей: {card.Cost}");
                return false;
            }

            if (card.BloodCost > 0)
            {
                int totalBloodAvailable = 0;
                foreach (var c in PlayerBoard)
                    if (!c.IsEmpty && IsSacrificable(c))
                        totalBloodAvailable += c.HasAbility(Ability.WorthySacrifice) ? 3 : 1;

                if (totalBloodAvailable < card.BloodCost)
                {
                    ShowMessage($"Не хватает живых жертв: {card.BloodCost}");
                    return false;
                }

                List<int> sacrificeIndices = new List<int>();
                int currentBlood = 0;
                while (currentBlood < card.BloodCost)
                {
                    int slot = InputSystem.SelectBoardSlot(GetVisualQueue(), EnemyBoard, PlayerBoard, $"ЖЕРТВА {currentBlood}/{card.BloodCost} (BACKSPACE - Отмена)", sacrificeIndices);
                    if (slot == -1)
                        return false;
                    if (PlayerBoard[slot].IsEmpty || sacrificeIndices.Contains(slot) || !IsSacrificable(PlayerBoard[slot]))
                    {
                        ShowMessage("Нельзя пожертвовать!");
                        continue;
                    }
                    sacrificeIndices.Add(slot);
                    currentBlood += PlayerBoard[slot].HasAbility(Ability.WorthySacrifice) ? 3 : 1;
                }

                foreach (int index in sacrificeIndices)
                {
                    Card sacrificeTarget = PlayerBoard[index];
                    if (sacrificeTarget.HasAbility(Ability.ManyLives))
                        ShowMessage("Кошка не умирает!");
                    else
                    {
                        if (sacrificeTarget.HasAbility(Ability.Unkillable))
                        {
                            SigilLogic.OnCardDie(sacrificeTarget, index, true);
                            ShowMessage("Бессмертие!");
                        }
                        PlayerBoard[index] = Card.CreateEmpty();
                        Game.Bones++;
                    }
                }

                Render();
            }

            int targetSlot = -1;
            bool validPlacement = false;
            while (!validPlacement)
            {
                targetSlot = InputSystem.SelectBoardSlot(GetVisualQueue(), EnemyBoard, PlayerBoard, $"Куда поставить {card.Name}?");
                if (targetSlot == -1)
                    return false;
                if (!PlayerBoard[targetSlot].IsEmpty)
                    ShowMessage("Место занято!");
                else
                    validPlacement = true;
            }

            if (card.Cost > 0)
                Game.Bones -= card.Cost;

            PlayerBoard[targetSlot] = card;

            if (Game.PlayerTotemTribe != Tribe.None && (card.Tribe == Game.PlayerTotemTribe || card.Type == CardType.Amalgam))
            {
                if (!card.Abilities.Contains(Game.PlayerTotemAbility))
                    card.Abilities.Add(Game.PlayerTotemAbility);
            }

            SigilSystem.OnCardPlayed(card, targetSlot);
            TalkingCardSystem.OnCardPlayed(card.Name);

            for (int i = 0; i < 4; i++)
            {
                if (i == targetSlot)
                    continue;
                Card enemyCard = EnemyBoard[i];
                if (!enemyCard.IsEmpty && enemyCard.HasAbility(Ability.Guardian))
                {
                    if (EnemyBoard[targetSlot].IsEmpty)
                    {
                        Render();
                        Thread.Sleep(200);
                        EnemyBoard[targetSlot] = enemyCard;
                        EnemyBoard[i] = Card.CreateEmpty();
                        ShowMessage($"{enemyCard.Name.ToUpper()} СРЕАГИРОВАЛ!");
                        break;
                    }
                }
            }

            Game.PlayerArm.Cards.Remove(card);
            LastPlayedSlot = targetSlot;
            Render();
            return true;
        }

        public static void LeshyAI_TurnLogic(int turnCount, MapNodeType type)
        {
            if (type == MapNodeType.Boss && Dialog_system.CurrentFace == FaceType.Angler)
            {
                if (Game.BossLives == 2)
                {
                    if (turnCount % 2 == 0)
                    {
                        ProcessAnglerHook();
                    }
                }
                else if (Game.BossLives == 1)
                {
                    if (turnCount % 2 == 0)
                    {
                        bool spawned = false;

                        for (int i = 0; i < 4; i++)
                        {
                            if (!PlayerBoard[i].IsEmpty && EnemyBoard[i].IsEmpty)
                            {
                                EnemyBoard[i] = Card.CreateFromName("ведро с приманкой");
                                spawned = true;
                            }
                        }

                        if (spawned)
                        {
                            Dialog_system.DialogueSystem.PrintDialogue("Больше наживки...");
                            Render();
                            Thread.Sleep(600);
                        }
                    }
                }
            }

            if (Game.IsTutorial && type == MapNodeType.Woodcarver)
                return;

            if (IsStarvationMode)
            {
                // Леший пытается поставить карту "Голод" в первую свободную очередь
                for (int i = 0; i < 4; i++)
                {
                    if (EnemyQueue[i].IsEmpty)
                    {
                        EnemyQueue[i] = Card.CreateFromName("голод");
                        ShowMessage("ГОЛОД!");
                        return; // Ставит по одной за ход
                    }
                }
                // Если очередь полна, пробуем на доску (если там пусто)
                for (int i = 0; i < 4; i++)
                {
                    if (EnemyBoard[i].IsEmpty)
                    {
                        EnemyBoard[i] = Card.CreateFromName("голод");
                        ShowMessage("ГОЛОД!");
                        return;
                    }
                }
                return; // Если всё занято, ничего не делаем, ждем места
            }

            int cardsToAdd = 1;
            Random rnd = new Random();

            if (!Game.IsTutorial && (turnCount > 3 || type == MapNodeType.EliteBattle))
            {
                if (rnd.Next(100) < GameConfig.AI.DoublePlayChance)
                {
                    cardsToAdd = 2;
                }
            }

            for (int i = 0; i < cardsToAdd; i++)
            {
                LeshyAI_AddOneCard();
            }
        }

        public static bool LeshyAI_MoveQueueToBoard()
        {
            bool moved = false;
            for (int i = 0; i < 4; i++)
            {
                if (EnemyBoard[i].IsEmpty && !EnemyQueue[i].IsEmpty)
                {
                    EnemyBoard[i] = EnemyQueue[i];
                    EnemyQueue[i] = Card.CreateEmpty();
                    if (IsTotemBattle)
                    {
                        if ((EnemyBoard[i].Tribe == EnemyTotemTribe || EnemyBoard[i].Type == CardType.Amalgam)
                            && !EnemyBoard[i].Abilities.Contains(EnemyTotemAbility))
                        {
                            EnemyBoard[i].Abilities.Add(EnemyTotemAbility);
                        }
                    }
                    moved = true;
                }
            }
            return moved;
        }

        public static void LeshyAI_AddOneCard()
        {
            if (EnemyDeck == null)
                return;

            List<int> emptySlots = new List<int>();
            for (int i = 0; i < 4; i++)
                if (EnemyQueue[i].IsEmpty)
                    emptySlots.Add(i);

            if (emptySlots.Count > 0)
            {
                string newCard = EnemyDeck.Draw();
                if (newCard != null)
                {
                    int targetSlot = -1;
                    if (GameConfig.AI.UseRandomPlacement)
                    {
                        targetSlot = emptySlots[new Random().Next(emptySlots.Count)];
                    }
                    else
                    {
                        foreach (int priorityIdx in GameConfig.AI.SlotPriority)
                        {
                            if (emptySlots.Contains(priorityIdx))
                            {
                                targetSlot = priorityIdx;
                                break;
                            }
                        }
                    }

                    if (targetSlot != -1)
                        EnemyQueue[targetSlot] = Card.CreateFromName(newCard);
                }
            }
        }

        public static void LeshyAI_AddSpecificCardToQueue(string cardName)
        {
            for (int i = 0; i < 4; i++)
            {
                if (EnemyQueue[i].IsEmpty)
                {
                    EnemyQueue[i] = Card.CreateFromName(cardName);
                    return;
                }
            }
        }

        public static void Render(int selectedBoardSlot = -1, int selectedHandSlot = -1)
        {
            Console.CursorVisible = false;
            Graphics.ResetBuffer();
            UpdateDynamicStats();
            Game.RenderBattleFrame(EnemyQueue, EnemyBoard, PlayerBoard, selectedBoardSlot);
            Layout.ClearArea(0, HAND_Y, Graphics.Width, 20);
            Game.PlayerArm.Render(selectedHandSlot);

            if (Dialog_system.CurrentFace == FaceType.Angler && Game.BossLives == 2)
            {
                int targetSlot = GetAnglerTargetSlot();
                if (targetSlot != -1)
                {
                    int hookX = Layout.BoardX + (targetSlot * 12) + 2;
                    int hookY = 25;
                    Graphics.Write(hookX, hookY, "  _J  ", ConsoleColor.Red, ConsoleColor.Black);
                    Graphics.Write(hookX, hookY + 1, " ЦЕЛЬ ", ConsoleColor.Red, ConsoleColor.Black);
                }
            }

            Graphics.Display();
        }

        private static int GetAnglerTargetSlot()
        {
            int targetSlot = LastPlayedSlot;
            if (targetSlot == -1 || targetSlot > 3 || PlayerBoard[targetSlot].IsEmpty)
            {
                targetSlot = -1;
                for (int i = 0; i < 4; i++)
                    if (!PlayerBoard[i].IsEmpty)
                    {
                        targetSlot = i;
                        break;
                    }
            }
            return targetSlot;
        }

        private static void ProcessAnglerHook()
        {
            int targetSlot = GetAnglerTargetSlot();
            if (targetSlot != -1 && !PlayerBoard[targetSlot].IsEmpty)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Попалась!");
                ShowMessage("*КРЮК*");
                Card stolenCard = PlayerBoard[targetSlot];
                PlayerBoard[targetSlot] = Card.CreateEmpty();
                if (!EnemyBoard[targetSlot].IsEmpty)
                    SigilLogic.OnCardDie(EnemyBoard[targetSlot], targetSlot, false);
                EnemyBoard[targetSlot] = stolenCard;
                Render();
                Thread.Sleep(1000);
            }
            LastPlayedSlot = -1;
        }

        public static void DrawFromDeck(bool showMessage = true)
        {
            if (CurrentDeck == null)
                return;
            string card = CurrentDeck.Draw();
            if (card != null)
                Game.PlayerArm.Draw(card);
            else if (showMessage)
                ShowMessage("Колода пуста!");
        }

        public static void UpdateDynamicStats()
        {
            for (int i = 0; i < 4; i++)
            {
                if (!PlayerBoard[i].IsEmpty)
                    PlayerBoard[i].DisplayAttack = PlayerBoard[i].Attack;
                if (!EnemyBoard[i].IsEmpty)
                    EnemyBoard[i].DisplayAttack = EnemyBoard[i].Attack;
            }

            if (IsTotemBattle)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (!EnemyBoard[i].IsEmpty
                        && (EnemyBoard[i].Tribe == EnemyTotemTribe || EnemyBoard[i].Type == CardType.Amalgam)
                        && !EnemyBoard[i].Abilities.Contains(EnemyTotemAbility))
                    {
                        EnemyBoard[i].Abilities.Add(EnemyTotemAbility);
                    }

                    if (!EnemyQueue[i].IsEmpty
                        && (EnemyQueue[i].Tribe == EnemyTotemTribe || EnemyQueue[i].Type == CardType.Amalgam)
                        && !EnemyQueue[i].Abilities.Contains(EnemyTotemAbility))
                    {
                        EnemyQueue[i].Abilities.Add(EnemyTotemAbility);
                    }
                }
            }

            if (Game.PlayerTotemTribe != Tribe.None)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (!PlayerBoard[i].IsEmpty
                        && (PlayerBoard[i].Tribe == Game.PlayerTotemTribe || PlayerBoard[i].Type == CardType.Amalgam)
                        && !PlayerBoard[i].Abilities.Contains(Game.PlayerTotemAbility))
                    {
                        PlayerBoard[i].Abilities.Add(Game.PlayerTotemAbility);
                    }
                }
            }

            SigilSystem.UpdatePassiveStats(PlayerBoard, EnemyBoard);
            SigilSystem.UpdatePassiveStats(EnemyBoard, PlayerBoard);
        }

        private static void PerformGiantSwordAnimation()
        {
            string[] giantSwordFrame1 =
            {
                @"      |      ",
                @"    __|__    ",
                @"   |  |  |   ",
                @"   |  |  |   ",
                @"   |  |  |   ",
                @"   |  |  |   ",
                @"   \  |  /   ",
                @"    \ | /    ",
                @"     \|/     "
            };

            int startX = Layout.BoardX + 18;
            int startY = 18;

            for (int i = 0; i < giantSwordFrame1.Length; i++)
                Graphics.Write(startX, startY + i - 5, giantSwordFrame1[i], ConsoleColor.Red, ConsoleColor.Black);

            Graphics.Display();
            Thread.Sleep(300);
            Render();

            for (int i = 0; i < giantSwordFrame1.Length; i++)
                Graphics.Write(startX, startY + i + 2, giantSwordFrame1[i], ConsoleColor.DarkRed, ConsoleColor.Black);

            Graphics.Display();
            Thread.Sleep(100);
            Layout.Move(Layout.BoardX + 1, 0);
            Thread.Sleep(50);
            Layout.Move(Layout.BoardX, 0);
            Thread.Sleep(200);
        }

        private static void PerformAttackAnimation(int slotIndex, bool isPlayerAttack)
        {
            if (!isPlayerAttack)
            {
                Card attacker = EnemyBoard[slotIndex];
                if (attacker.Type == CardType.TheMoon)
                {
                    PerformGiantSwordAnimation();
                    return;
                }
            }

            Card[] visualPlayerBoard = (Card[])PlayerBoard.Clone();
            Card[] visualEnemyBoard = (Card[])EnemyBoard.Clone();
            Card[] activeRow = isPlayerAttack ? visualPlayerBoard : visualEnemyBoard;
            Card original = activeRow[slotIndex];

            Card swordFrame1 = isPlayerAttack
                ? new Card(CardType.Sword_1, "МЕЧ", 0, 0, 0, 0, null)
                : new Card(CardType.Sword_1_Down, "МЕЧ", 0, 0, 0, 0, null);

            Card swordFrame2 = isPlayerAttack
                ? new Card(CardType.Sword_2, "МЕЧ", 0, 0, 0, 0, null)
                : new Card(CardType.Sword_2_Down, "МЕЧ", 0, 0, 0, 0, null);

            activeRow[slotIndex] = swordFrame1;
            Game.RenderBattleFrame(EnemyQueue, visualEnemyBoard, visualPlayerBoard, -1);
            Graphics.Display();
            Thread.Sleep(200);

            activeRow[slotIndex] = swordFrame2;
            Game.RenderBattleFrame(EnemyQueue, visualEnemyBoard, visualPlayerBoard, -1);
            Graphics.Display();
            Thread.Sleep(200);

            activeRow[slotIndex] = original;
        }

        private static void SpawnEightBears()
        {
            Dialog_system.DialogueSystem.PrintDialogue("СЛИШКОМ БЫСТРО...", 50);
            for (int i = 0; i < 4; i++)
            {
                EnemyBoard[i] = Card.CreateEmpty();
                EnemyQueue[i] = Card.CreateEmpty();
            }

            for (int i = 0; i < 4; i++)
            {
                Card bearBoard = Card.CreateFromName("гризли");
                if (!bearBoard.HasAbility(Ability.MightyLeap))
                    bearBoard.Abilities.Add(Ability.MightyLeap);
                EnemyBoard[i] = bearBoard;

                Card bearQueue = Card.CreateFromName("гризли");
                if (!bearQueue.HasAbility(Ability.MightyLeap))
                    bearQueue.Abilities.Add(Ability.MightyLeap);
                EnemyQueue[i] = bearQueue;
            }

            Render();
            Thread.Sleep(1500);
        }

        private static void ShowMessage(string msg)
        {
            Layout.ClearArea(Layout.BoardX, MESSAGE_Y, 60, 1);
            Layout.WriteAt(Layout.BoardX, MESSAGE_Y, $" >>> {msg} <<<", ConsoleColor.Yellow);
            Graphics.Display();
            Thread.Sleep(600);
            Layout.ClearArea(Layout.BoardX, MESSAGE_Y, 60, 1);
            Graphics.Display();
        }

        private static object[] GetVisualQueue()
        {
            object[] visualQueue = new object[4];
            for (int i = 0; i < 4; i++)
                visualQueue[i] = (EnemyQueue[i] == null || EnemyQueue[i].IsEmpty) ? "стрелка" : (object)EnemyQueue[i];
            return visualQueue;
        }

        private static void SetupBoss_Prospector()
        {
            Dialog_system.CurrentFace = FaceType.Prospector;
            EnemyQueue[0] = Card.CreateFromName("мул");
            EnemyQueue[2] = Card.CreateFromName("кайот");
            EnemyDeck = new Game.Deck(new List<string> { "гадюка", "кайот", "гадюка", "волчонок", "крот" });
        }

        private static void SetupBoss_Angler()
        {
            Dialog_system.CurrentFace = FaceType.Angler;
            Dialog_system.DialogueSystem.PrintDialogue("Рыбка, рыбка...");
            EnemyQueue[0] = Card.CreateFromName("зимородок");
            EnemyQueue[3] = Card.CreateFromName("зимородок");
            EnemyDeck = new Game.Deck(new List<string> { "жаба", "жаба", "зимородок", "зимородок", "жаба" });
        }

        private static void SetupBoss_Trapper()
        {
            Dialog_system.CurrentFace = FaceType.Trapper;
            Dialog_system.DialogueSystem.PrintDialogue("Мои ловушки готовы...");
            for (int i = 0; i < 4; i++)
            {
                EnemyBoard[i] = Card.CreateEmpty();
                EnemyQueue[i] = Card.CreateEmpty();
            }
            EnemyBoard[0] = Card.CreateFromName("странная лягушка");
            EnemyBoard[2] = Card.CreateFromName("странная лягушка");
            EnemyBoard[3] = Card.CreateFromName("прыгающая ловушка");
            EnemyQueue[1] = Card.CreateFromName("странная лягушка");
            EnemyDeck = new Game.Deck(new List<string> { "жаба", "ворон", "гадюка", "олень" });
        }

        private static void SetupBoss_Leshy()
        {
            Game.BossLives = 3;
            Dialog_system.DialogueSystem.PrintDialogue("ХОРОШО. ПОСМОТРИМ, ЧЕМУ ТЫ НАУЧИЛСЯ.");
            for (int i = 0; i < 4; i++)
            {
                EnemyQueue[i] = Card.CreateEmpty();
                EnemyBoard[i] = Card.CreateEmpty();
            }
            EnemyQueue[0] = Card.CreateFromName("богомол бог");
            EnemyBoard[2] = Card.CreateFromName("кроточел");
            EnemyDeck = new Game.Deck(new List<string> { "амальгама", "богомол", "богомол бог", "улей", "гадюка" });
        }

        private static void SetupEnemies(MapNodeType type, int yLevel)
        {
            if (type == MapNodeType.Boss)
            {
                switch (Game.CurrentBiome)
                {
                    case BiomeType.Forest:
                        SetupBoss_Prospector();
                        break;
                    case BiomeType.Wetlands:
                        SetupBoss_Angler();
                        break;
                    case BiomeType.Snow:
                        SetupBoss_Trapper();
                        break;
                    case BiomeType.Final:
                        SetupBoss_Leshy();
                        break;
                }
                return;
            }

            bool isElite = (type == MapNodeType.EliteBattle);

            if (Game.IsTutorial && type == MapNodeType.EliteBattle)
            {
                EnemyTotemTribe = Tribe.Canine;
                EnemyTotemAbility = Ability.Airborne;
                EnemyDeck = new Game.Deck(new List<string> { "волк", "кайот", "гончая", "волк", "вожак" });
            }
            else if (isElite && EnemyTotemTribe == Tribe.None)
            {
                Random r = new Random();
                Tribe[] t = { Tribe.Canine, Tribe.Insect, Tribe.Avian, Tribe.Reptile, Tribe.Hooved };
                Ability[] a = { Ability.Airborne, Ability.Deathtouch, Ability.MightyLeap, Ability.SharpQuills, Ability.BifurcatedStrike };
                EnemyTotemTribe = t[r.Next(t.Length)];
                EnemyTotemAbility = a[r.Next(a.Length)];
                EnemyDeck = new Game.Deck(EnemyDeckPresets.GetRandomDeck(isElite));
            }
            else
            {
                EnemyDeck = new Game.Deck(EnemyDeckPresets.GetRandomDeck(isElite));
            }

            Random rnd = new Random();
            int cardsToQueue = isElite ? 3 : 2;
            for (int i = 0; i < cardsToQueue; i++)
            {
                string cardName = EnemyDeck.Draw();
                if (cardName != null)
                {
                    List<int> emptySlots = new List<int>();
                    for (int s = 0; s < 4; s++)
                        if (EnemyQueue[s].IsEmpty)
                            emptySlots.Add(s);
                    if (emptySlots.Count > 0)
                        EnemyQueue[emptySlots[rnd.Next(emptySlots.Count)]] = Card.CreateFromName(cardName);
                }
            }
        }

        public static void SearchDeckAndDraw()
        {
            if (CurrentDeck == null || CurrentDeck.Count == 0)
            {
                ShowMessage("Колода пуста!");
                return;
            }

            List<string> cardsInDeck = CurrentDeck.GetContentList();
            int index = 0;
            bool selected = false;

            while (!selected)
            {
                Graphics.ClearArea(Layout.BoardX, 10, 60, 25);
                Layout.WriteAt(Layout.BoardX, 10, "ЛУПА: ВЫБЕРИ КАРТУ", ConsoleColor.Cyan);
                for (int i = 0; i < cardsInDeck.Count; i++)
                {
                    int y = 12 + ((i - (index - 5)) * 2);
                    if (i >= index - 5 && i <= index + 5)
                    {
                        string prefix = (i == index) ? "> " : "  ";
                        ConsoleColor color = (i == index) ? ConsoleColor.White : ConsoleColor.Gray;
                        Layout.WriteAt(Layout.BoardX, y, $"{prefix}{cardsInDeck[i]}", color);
                    }
                }

                Graphics.Display();
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                {
                    index--;
                    if (index < 0)
                        index = cardsInDeck.Count - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    index++;
                    if (index >= cardsInDeck.Count)
                        index = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    Game.PlayerArm.Draw(cardsInDeck[index]);
                    CurrentDeck.RemoveSpecificCard(cardsInDeck[index]);
                    ShowMessage($"Взято: {cardsInDeck[index]}");
                    selected = true;
                }
            }

            Render();
        }

        private static void CheckNewSigils()
        {
            List<Card> allCards = new List<Card>();
            allCards.AddRange(PlayerBoard);
            allCards.AddRange(EnemyBoard);
            for (int i = 0; i < 4; i++)
                if (!EnemyQueue[i].IsEmpty)
                    allCards.Add(EnemyQueue[i]);

            bool newFound = false;
            foreach (var card in allCards)
            {
                if (card.IsEmpty)
                    continue;
                foreach (var ability in card.Abilities)
                {
                    if (!ExplainedSigils.Contains(ability))
                    {
                        ExplainAbility(ability, card.Name);
                        ExplainedSigils.Add(ability);
                        newFound = true;
                    }
                }
            }

            if (newFound)
                Render();
        }

        private static void ExplainAbility(Ability ability, string cardName)
        {
            string text = AbilityDescriber.GetDescription(ability, cardName);
            if (!string.IsNullOrEmpty(text))
                Dialog_system.DialogueSystem.PrintDialogue(text);
        }

        private static bool IsSacrificable(Card card)
        {
            if (UnsacrificableTypes.Contains(card.Type))
                return false;
            string n = card.Name.ToUpper();
            if (UnsacrificableNames.Any(name => n.Contains(name)))
                return false;
            return true;
        }
    }
}