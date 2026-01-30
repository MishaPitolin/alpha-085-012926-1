using System;
using System.Threading;
using System.Collections.Generic;

namespace alpha_073_011626
{
    public static class TrainingGame
    {
        // Флаг, указывающий, что идет самый первый заскриптованный бой
        public static bool IsScriptedEncounter = false;

        private static Card[] Q => BattleSystem.EnemyQueue;
        private static Card[] E => BattleSystem.EnemyBoard;
        private static Card[] P => BattleSystem.PlayerBoard;

        public static void RunTutorial()
        {
            Game.SetupConsole();

            Game.IsTutorial = true;
            IsScriptedEncounter = true;

            // === ИЗМЕНЕНИЕ: 1 ЖИЗНЬ В ОБУЧЕНИИ ===
            Game.CandlesVisible = true; // Показываем свечи
            Game.PlayerLives = 1;       // Ставим 1 жизнь
            Game.BossLives = 0;
            // =====================================

            BattleSystem.IsBattleOver = false;

            BattleSystem.InitializeBattle(MapNodeType.Start);
            for (int i = 0; i < 4; i++)
            {
                Q[i] = Card.CreateEmpty();
                E[i] = Card.CreateEmpty();
                P[i] = Card.CreateEmpty();
            }

            Decks.SetupTutorialState();
            ScaleSystem.Balance = 0;
            Game.Bones = 0;

            Dialog_system.Dialog_Leshy_1();
            RenderStep();
            Dialog_system.Dialog_Leshy_3();


            // --- СЦЕНА 2: БЕЛКА ---
            bool squirrelPlayed = false;
            while (!squirrelPlayed)
            {
                int handIndex = InputSystem.SelectCardInHand(Game.PlayerArm.Cards, "ВЫБЕРИ БЕЛКУ (ENTER)");
                if (handIndex < 0 || handIndex >= Game.PlayerArm.Cards.Count) continue;

                Card selected = Game.PlayerArm.Cards[handIndex];
                if (selected.Name.ToUpper().Contains("БЕЛКА") || selected.Type == CardType.Squirrel)
                {
                    BattleSystem.TryPlayCard(handIndex);
                    if (CountCardsOnBoard(P) > 0) squirrelPlayed = true;
                }
                else
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Сначала Белку. Она бесплатная.");
                    RenderStep();
                }
            }

            // --- СЦЕНА 3: ГОРНОСТАЙ ---
            Dialog_system.Dialog_Leshy_5();
            bool stoatPlayed = false;
            while (!stoatPlayed)
            {
                int handIndex = InputSystem.SelectCardInHand(Game.PlayerArm.Cards, "ТЕПЕРЬ СЫГРАЙ ГОРНОСТАЯ");
                if (handIndex < 0 || handIndex >= Game.PlayerArm.Cards.Count) continue;

                Card selected = Game.PlayerArm.Cards[handIndex];
                if (selected.Name.ToUpper().Contains("ГОРНОСТАЙ") || selected.Type == CardType.Ermine)
                {
                    int prevCount = Game.PlayerArm.Cards.Count;
                    BattleSystem.TryPlayCard(handIndex);
                    if (Game.PlayerArm.Cards.Count < prevCount)
                    {
                        stoatPlayed = true;
                        Dialog_system.Dialog_SacrificeAccepted();
                        Dialog_system.Dialog_ExplainBones();
                    }
                }
                else
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Нужен Горностай.");
                    RenderStep();
                }
            }

            // --- СЦЕНА 4: ПЕРВЫЙ УДАР ---
            WaitForTab();
            BattleSystem.CombatPhase(true); // Ваш удар
            Dialog_system.Dialog_Leshy_9(); // "Мой ход..."

            // Леший ставит Кайота
            int stoatSlot = -1;
            for (int i = 0; i < 4; i++) if (!P[i].IsEmpty) stoatSlot = i;
            if (stoatSlot == -1) stoatSlot = 0;

            E[stoatSlot] = Card.CreateFromName("кайот");
            ShowInfo("ЛЕШИЙ СЫГРАЛ КАЙОТА!");
            RenderStep();
            Thread.Sleep(1000);

            BattleSystem.CombatPhase(false); // Удар Лешего

            // --- СЦЕНА 5: ДОБИВАНИЕ ---
            Dialog_system.DialogueSystem.PrintDialogue("Горностай выжил. Закончи это.");

            // Даем ресурсы для быстрой победы
            BattleSystem.Squirrels = 5;
            BattleSystem.EnemyDeck = new Game.Deck(new List<string>()); // Враг больше не призывает

            while (!BattleSystem.IsBattleOver)
            {
                BattleSystem.PlayerTurn_Draw();
                RenderStep();
                BattleSystem.PlayerTurn_Play();

                if (CheckEndGame()) break;

                BattleSystem.CombatPhase(true);
                if (CheckEndGame()) break;
                SigilSystem.ResolveEndOfTurn(BattleSystem.PlayerBoard, true);

                if (BattleSystem.LeshyAI_MoveQueueToBoard()) { RenderStep(); Thread.Sleep(600); }

                BattleSystem.CombatPhase(false);
                if (CheckEndGame()) break;
                SigilSystem.ResolveEndOfTurn(BattleSystem.EnemyBoard, false);
            }

            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // Если игрок умудрился проиграть в обучении
            if (ScaleSystem.Balance <= -5)
            {
                // Смерть в туториале обрабатывается здесь же
                HandleTutorialDeath();
                IsScriptedEncounter = false;
                return;
            }

            // ПОБЕДА В ОБУЧЕНИИ
            Dialog_system.Dialog_Victory();
            Dialog_system.DialogueSystem.PrintDialogue("Ты вспомнил основы.");

            // === ВАЖНО: ВОССТАНОВЛЕНИЕ СВЕЧЕЙ ПОСЛЕ ОБУЧЕНИЯ ===
            Game.PlayerLives = 2;       // Восстанавливаем 2 жизни
            Game.CandlesVisible = true; // Включаем их отображение для карты
            Game.BossLives = 0;         // Убеждаемся, что это не режим босса
            // ====================================

            Dialog_system.DialogueSystem.PrintDialogue("А теперь взгляни на карту...");
            Thread.Sleep(1000);

            // Завершаем скриптовый бой
            IsScriptedEncounter = false;
        }

        // === СПЕЦИАЛЬНЫЙ МЕТОД СМЕРТИ ДЛЯ ПЕРВОГО ТУТОРИАЛА ===
        public static void HandleTutorialDeath()
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            // 1. Темный экран, загадочная фраза
            Dialog_system.DialogueSystem.PrintDialogue("Холод... Темнота...", 50);
            Thread.Sleep(500);

            // 2. Включаем свечи визуально
            Game.CandlesVisible = true;
            Game.PlayerLives = 2; // Ставим 2, чтобы показать одну потухающей

            // 3. Рисуем пустой стол, чтобы игрок увидел свечи
            BattleSystem.InitializeBattle(MapNodeType.Start);
            BattleSystem.Render();

            // 4. Леший объясняет правила (ТОЛЬКО СЕЙЧАС)
            Dialog_system.Dialog_ExplainCandles();

            // 5. Анимация потери одной жизни
            Game.AnimateCandleLoss(false);
            // Теперь визуально одна свеча. Устанавливаем фактическое значение.
            Game.PlayerLives = 1;

            Dialog_system.DialogueSystem.PrintDialogue("Вставай. Попробуй снова.");
            Thread.Sleep(1000);

            // При смерти в обучении мы не выходим в Program.cs, а сразу запускаем карту
            Game.IsTutorial = true;
            Game.IsEndlessRun = false;
            Game.CurrentBiome = BiomeType.Forest;

            // Выдаем стартовую колоду
            Game.RunDeck = new List<string> { "волк", "горностай", "опоссум", "шкура кролика", "шкура кролика" };
            Game.Items.Clear();
            Game.AddItem(ItemType.SquirrelBottle);

            // Открываем карту
            MapScreen.ShowMap();
        }

        private static void WaitForTab()
        {
            bool tabPressed = false;
            int promptY = 34;
            int width = Layout.RightZoneX - Layout.BoardX;
            while (!tabPressed)
            {
                RenderStep();
                Layout.ClearArea(Layout.BoardX, promptY, width, 1);
                Layout.WriteAt(Layout.BoardX, promptY, "Нажми TAB, чтобы завершить ход.", ConsoleColor.Green);
                Graphics.Display();
                if (Console.ReadKey(true).Key == ConsoleKey.Tab) tabPressed = true;
            }
            Layout.ClearArea(Layout.BoardX, promptY, width, 1);
        }

        private static int CountCardsOnBoard(Card[] board) { int c = 0; foreach (var x in board) if (!x.IsEmpty) c++; return c; }
        private static bool CheckEndGame() => ScaleSystem.Balance >= 5 || ScaleSystem.Balance <= -5;
        private static void RenderStep() => BattleSystem.Render(-1);
        private static void ShowInfo(string text)
        {
            int msgY = 48;
            Layout.ClearArea(Layout.BoardX, msgY, 40, 1);
            Layout.WriteAt(Layout.BoardX, msgY, $" >>> {text} <<<", ConsoleColor.Yellow);
            Graphics.Display();
            Thread.Sleep(1000);
            Layout.ClearArea(Layout.BoardX, msgY, 40, 1);
        }
    }
}