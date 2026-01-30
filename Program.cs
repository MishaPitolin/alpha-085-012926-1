using System;
using System.Collections.Generic;
using System.Threading;

namespace alpha_073_011626
{
    internal class Program
    {
        static int _cheatCodeCounter = 0;

        static void Main(string[] args)
        {
            Game.SetupConsole();
            RunMainMenu();
        }

        static void RunMainMenu()
        {
            string[] options = { "НОВАЯ ИГРА (СЮЖЕТ)", "БЕСКОНЕЧНЫЙ РЕЖИМ", "ВЫХОД" };
            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();
                DrawLogo();
                int menuX = Layout.BoardX;
                for (int i = 0; i < options.Length; i++)
                {
                    int y = 12 + (i * 2);
                    if (i == selectedIndex)
                        Layout.WriteAt(menuX, y, $" > {options[i]} < ", ConsoleColor.Black, ConsoleColor.White);
                    else
                        Layout.WriteAt(menuX, y, $"   {options[i]}   ", ConsoleColor.Gray);
                }
                var keyInfo = Console.ReadKey(true);
                if (keyInfo.KeyChar == '9')
                {
                    _cheatCodeCounter++;
                    if (_cheatCodeCounter >= 3) { _cheatCodeCounter = 0; DebugHelper.Run(); continue; }
                }
                else _cheatCodeCounter = 0;

                if (keyInfo.Key == ConsoleKey.UpArrow) { selectedIndex--; if (selectedIndex < 0) selectedIndex = options.Length - 1; }
                else if (keyInfo.Key == ConsoleKey.DownArrow) { selectedIndex++; if (selectedIndex >= options.Length) selectedIndex = 0; }
                else if (keyInfo.Key == ConsoleKey.Enter) HandleMenuSelection(selectedIndex);
            }
        }

        static void HandleMenuSelection(int index)
        {
            if (index == 0) RunStoryCampaign();
            else if (index == 1) RunEndlessMode();
            else if (index == 2) Environment.Exit(0);
        }

        static void RunEndlessMode()
        {
            ResetGameState();
            Game.IsTutorial = false;
            Game.IsEndlessRun = true;
            Game.CurrentBiome = BiomeType.Forest;
            Game.CandlesVisible = true;
            Game.RunDeck = new List<string> { "волк", "горностай", "опоссум", "черепаха", "шкура волка", "шкура волка" };
            Game.AddItem(ItemType.SquirrelBottle);
            MapScreen.ShowMap();
        }

        static void RunStoryCampaign()
        {
            Game.StoryDeaths = 0;
            Game.TalkingCardsAwake = false;

            while (true)
            {
                ResetGameState();
                Game.IsEndlessRun = false;
                Game.IsTutorial = true;
                Game.OuroborosAttack = 1;
                Game.OuroborosHealth = 1;

                if (Game.StoryDeaths < 2)
                {
                    // Тут: обучение
                    if (Game.StoryDeaths == 0)
                    {
                        TrainingGame.IsScriptedEncounter = true;
                        TrainingGame.RunTutorial();
                        TrainingGame.IsScriptedEncounter = false;
                    }

                    Game.RunDeck = new List<string> { "горностай", "черепаха", "волк", "волк" };

                    // Диалог про свечи после первой смерти
                    if (Game.StoryDeaths == 1)
                    {
                        Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

                        // Рисуем стол, чтобы игрок видел свечи
                        Game.RenderBattleFrame(new Card[4], new Card[4], new Card[4]);

                        Dialog_system.Dialog_ExplainCandles();
                        Thread.Sleep(500);
                        Dialog_system.DialogueSystem.PrintDialogue("Я дал тебе дым. Используй его, когда одна погаснет.");
                        Game.PlayerArm.Draw("дым");
                    }
                }
                else
                {
                    // Сюжет после двух смертей
                    Game.IsTutorial = false;
                    Game.TalkingCardsAwake = true;

                    Game.RunDeck = new List<string> { "горностай", "вонючка", "малорослый волк", "волк" };

                    Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                    Dialog_system.DrawFace(FaceType.Leshy);
                    Dialog_system.DialogueSystem.PrintDialogue("Карты... Они ведут себя странно.");
                    Thread.Sleep(1000);
                    Dialog_system.DialogueSystem.PrintDialogue("Горностай: Наконец-то. Ты проснулся.");
                    Thread.Sleep(800);
                    Dialog_system.DialogueSystem.PrintDialogue("Клоп: У нас мало времени. План в силе.");
                    Thread.Sleep(800);
                    Dialog_system.DialogueSystem.PrintDialogue("Мал.Волк: Боль... ");
                    Thread.Sleep(1000);
                }

                MapScreen.ShowMap();

                // Обработка смерти (конец забега)
                if (Game.PlayerLives <= 0)
                {
                    Game.StoryDeaths++;
                    Console.Clear();

                    if (Game.StoryDeaths == 1)
                    {
                        // Черный экран перед перезагрузкой
                        Dialog_system.DialogueSystem.PrintDialogue("...");
                    }
                    else if (Game.StoryDeaths == 2)
                    {
                        Dialog_system.DialogueSystem.PrintDialogue("Ты начинаешь понимать правила...");
                    }
                    else
                    {
                        Dialog_system.DialogueSystem.PrintDialogue("Вставай.");
                    }
                }
                else
                {
                    // Победа
                    break;
                }
            }
        }

        static void ResetGameState()
        {
            Game.PlayerLives = 2;
            Game.BossLives = 0;
            Game.CandlesVisible = true;
            Game.Teeth = 0;
            Game.Bones = 0;
            Game.Items.Clear();
            Game.ObtainedRareCards.Clear();
            Game.CurrentBiome = BiomeType.Forest;
            Game.PlayerTotemTribe = Tribe.None;
            Game.PlayerTotemAbility = Ability.None;
            BattleSystem.EnemyTotemTribe = Tribe.None;
            BattleSystem.EnemyTotemAbility = Ability.None;
        }

        static void DrawLogo()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            string logo = @"
   ___ _   _  _____  ___ ______   ______ _____ _____ _____ _   _ 
  |_  | \ | |/  ___|/   || ___ \  | ___ \_   _|  _  |  _  | \ | |
    | |  \| |\ `--./ /| || |_/ /  | |_/ / | | | | | | | | |  \| |
    | | . ` | `--. \/ /_||    /   |  __/  | | | | | | | | | . ` |
/\__/ / |\  |/\__/ /  | || |\ \   | |    _| |_\ \_/ | \_/ / |\  |
\____/\_| \_/\____/\_/___|_| \_|  \_|    \___/ \___/ \___/\_| \_/
";
            string[] lines = logo.Split('\n');
            int y = 2;
            foreach (var line in lines)
            {
                Layout.WriteAt(Layout.BoardX - 10, y++, line, ConsoleColor.DarkGreen);
            }
            Console.ResetColor();
        }
    }
}