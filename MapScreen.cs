using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public class MapScreen
    {
        struct Pixel { public string Symbol; public ConsoleColor Color; }

        static Pixel[,] displayBuffer = new Pixel[MapSettings.View.ScreenHeight, MapSettings.View.ScreenWidth];
        static bool[,] isOccupied = new bool[MapSettings.View.ScreenHeight, MapSettings.View.ScreenWidth];

        // --- СПРАЙТЫ ЛАНДШАФТА ---
        static class ForestSprites
        {
            public static readonly string[] TreeSmall = { @"▲" };
            public static readonly string[] TreeMedium = { @" ^ ", @"/|\" };
            public static readonly string[] TreeLarge = { @"  ▲  ", @" /#\ ", @"/###\" };
            public static readonly string[] Mountain = { @"  /\  ", @" /  \ ", @"/____\" };
            public static readonly string[] Grass = { @".", @",", @"`", @" " };
        }

        static class SwampSprites
        {
            public static readonly string[] DeadTreeSmall = { @"†" };
            public static readonly string[] DeadTreeMedium = { @" Y ", @" | " };
            public static readonly string[] DeadTreeLarge = { @" \│/ ", @"  │  ", @"──┴──" };
            public static readonly string[] MudPile = { @" _ ", @"( )" };
            public static readonly string[] WaterBits = { @"~", @"~", @"≈", @" " };
        }

        static class SnowSprites
        {
            public static readonly string[] Tree = { @" ❄ ", @"/|#" };
            public static readonly string[] Rock = { @" / \ ", @"( ❄ )" };
            public static readonly string[] Ground = { @".", @"*", @"°", @" " };
        }

        static class FinalSprites
        {
            public static readonly string[] Tree = { @" Ψ ", @"(|)" };
            public static readonly string[] Rock = { @" ▲ ", @"▲▲▲" };
            public static readonly string[] Ground = { @"*", @"+", @"x", @" " };
        }

        static class NodeSprites
        {
            public static readonly string[] Battle = { @"  __  ", @" (oo) ", @"  ''  " };
            public static readonly string[] EliteBattle = { @" [_ __ _] ", @"  |(oo)|  ", @"   \''/   " };
            public static readonly string[] BossProspector =
            {
                @"       ____       ",
                @"     _/.--.\_     ",
                @"    /-|(o^)|-\    ",
                @" .o._  \''/  _.o. ",
                @"/ \\ __|  |__ // \"
            };
            public static readonly string[] BossAngler =
            {
                @"    /        \    ",
                @"   J   .--.   J   ",
                @"  ( ) |(oo)| ( )  ",
                @"   ^   \''/   ^   ",
                @"     __|  |__     "
            };
            public static readonly string[] BossTrapper =
            {
                @"      |_||_|      ",
                @"   _   .--.   _   ",
                @"  //  |(oo)|  \\  ",
                @"  ||  \\''//  ||  ",
                @"  [] __|--|__ []  "
            };
            public static readonly string[] BossLeshy =
            {
                @"    _____||__     ",
                @"  _/ ___     \    ",
                @" /| |_|_|    |\   ",
                @"  | |_|_| __ |    ",
                @"  |_______||_|    "
            };
            public static readonly string[] BossGeneric = { @"                  ", @"                  ", @"                  ", @"                  ", @"                  " };
            public static readonly string[] Items = { @"  ___  ", @" |[=]| ", @" |___| " };
            public static readonly string[] CardChoice = { @" ---   ", @" |?|-- ", @" --/?/ ", @"  ---  " };
            public static readonly string[] CardCost = { @" ---   ", @" |♦|-- ", @" --/♦/ ", @"  ---  " };
            public static readonly string[] CardTribe = { @" ---   ", @" |>|-- ", @" --/</ ", @"  ---  " };
            public static readonly string[] Sacrifice = { @"  _.-`_  ", @" | (▽) | ", @" |_|||_| " };
            public static readonly string[] Fire = { @" `/\~ ", @" ==== " };
            public static readonly string[] Shop = { @"  ___  ", @" _|?|_ ", @" |___| " };
            public static readonly string[] Trapper = { @" /---\ ", @"|--0--|", @" \___/ " };
            public static readonly string[] Woodcarver = { @"   _   ", @"  (v)  ", @"  \^/  " };
            public static readonly string[] Mycologist = { @"  /--\     ", @"   || /--\ ", @"   || //   " };
            public static readonly string[] BoneLord = { @" --- ", @" |Х| ", @" --- " };
            public static readonly string[] Cave = { @"  / \  ", @" / ? \ ", @"/_____\ " };
            public static readonly string[] Start = { @"  ▲  ", @"СТАРТ" };
            public static readonly string[] NextLevel = { @"  ^  ", @"  |  ", @"  |  " };
        }

        public static string[] GetSprite(MapNodeType type)
        {
            switch (type)
            {
                case MapNodeType.Battle:
                    return NodeSprites.Battle;
                case MapNodeType.EliteBattle:
                    return NodeSprites.EliteBattle;
                case MapNodeType.Boss:
                    switch (Game.CurrentBiome)
                    {
                        case BiomeType.Forest:
                            return NodeSprites.BossProspector;
                        case BiomeType.Wetlands:
                            return NodeSprites.BossAngler;
                        case BiomeType.Snow:
                            return NodeSprites.BossTrapper;
                        case BiomeType.Final:
                            return NodeSprites.BossLeshy;
                        default:
                            return NodeSprites.BossGeneric;
                    }
                case MapNodeType.Items:
                    return NodeSprites.Items;
                case MapNodeType.CardChoice:
                    return NodeSprites.CardChoice;
                case MapNodeType.CardChoiceCost:
                    return NodeSprites.CardCost;
                case MapNodeType.CardChoiceTribe:
                    return NodeSprites.CardTribe;
                case MapNodeType.Sacrifice:
                    return NodeSprites.Sacrifice;
                case MapNodeType.Fire:
                    return NodeSprites.Fire;
                case MapNodeType.Trader:
                case MapNodeType.Shop:
                    return NodeSprites.Shop;
                case MapNodeType.Trapper:
                    return NodeSprites.Trapper;
                case MapNodeType.Woodcarver:
                    return NodeSprites.Woodcarver;
                case MapNodeType.Mycologist:
                    return NodeSprites.Mycologist;
                case MapNodeType.BoneLord:
                    return NodeSprites.BoneLord;
                case MapNodeType.CaveTrial:
                    return NodeSprites.Cave;
                case MapNodeType.Start:
                    return NodeSprites.Start;
                case MapNodeType.NextLevel:
                    return NodeSprites.NextLevel;
                default:
                    return NodeSprites.CardChoice;
            }
        }

        public static void ShowMap()
        {
            Console.CursorVisible = false;

            while (true)
            {
                MapSettings.Palette.ApplyBiomeColors(Game.CurrentBiome);
                Game.LevelTransitionTriggered = false;
                var map = MapGenerator.GenerateMap();
                MapNode currentNode = map[0][0];
                int scrollOffset = 0;
                int biomeSeed = new Random().Next();

                Console.BackgroundColor = ConsoleColor.Black;
                Console.Clear();
                Graphics.Init();

                bool levelActive = true;

                while (levelActive)
                {
                    if (Game.PlayerLives <= 0)
                    {
                        levelActive = false;
                        break;
                    }
                    if (Game.LevelTransitionTriggered)
                    {
                        levelActive = false;
                        break;
                    }

                    if (currentNode.Y > scrollOffset + 1)
                        scrollOffset = currentNode.Y - 1;

                    scrollOffset = Math.Min(scrollOffset, Math.Max(0, map.Count - MapSettings.View.VisibleRows));

                    RenderFullFrame(map, currentNode, scrollOffset, biomeSeed, null);
                    Layout.ClearLine(MapSettings.View.ScreenHeight + 1);

                    string biomeName = "ЛЕС";
                    if (Game.CurrentBiome == BiomeType.Wetlands) biomeName = "БОЛОТА";
                    else if (Game.CurrentBiome == BiomeType.Snow) biomeName = "СНЕГА";
                    else if (Game.CurrentBiome == BiomeType.Final) biomeName = "ФИНАЛ";

                    Layout.WriteAt(
                        Layout.BoardX,
                        MapSettings.View.ScreenHeight + 1,
                        $" [СТРЕЛКИ] Путь | [ENTER] Идти | {biomeName}: {currentNode.Y}/{map.Count - 2}",
                        ConsoleColor.Gray
                    );

                    if (currentNode.Children.Count == 0) break;

                    int selectionIndex = 0;
                    bool choiceMade = false;

                    while (!choiceMade)
                    {
                        RenderFullFrame(map, currentNode, scrollOffset, biomeSeed, currentNode.Children[selectionIndex]);
                        var key = Console.ReadKey(true).Key;

                        if (key == ConsoleKey.LeftArrow)
                        {
                            selectionIndex--;
                            if (selectionIndex < 0) selectionIndex = currentNode.Children.Count - 1;
                        }
                        else if (key == ConsoleKey.RightArrow)
                        {
                            selectionIndex++;
                            if (selectionIndex >= currentNode.Children.Count) selectionIndex = 0;
                        }
                        else if (key == ConsoleKey.Enter)
                        {
                            currentNode = currentNode.Children[selectionIndex];
                            choiceMade = true;
                            RunEvent(currentNode);

                            if (Game.PlayerLives <= 0)
                            {
                                levelActive = false;
                                break;
                            }

                            Console.Clear();
                            Graphics.Init();
                        }
                    }
                }

                if (Game.PlayerLives <= 0) break;

                if (Game.LevelTransitionTriggered)
                    PerformLevelTransition();
                else
                    break;
            }
        }

        private static void RunEvent(MapNode node)
        {
            Game.ValidateDeck();
            Console.Clear();
            Graphics.Init();

            Console.ForegroundColor = ConsoleColor.White;
            Layout.WriteAt(Layout.BoardX, 5, $"      >>> {node.Type} <<<");
            Graphics.Display();
            Thread.Sleep(500);

            switch (node.Type)
            {
                case MapNodeType.Items:
                    ItemSelectionScreen.Run();
                    break;
                case MapNodeType.Sacrifice:
                    SacrificeScreen.Run();
                    break;
                case MapNodeType.Fire:
                    CampfireScreen.Run();
                    break;
                case MapNodeType.Trapper:
                    TrapperShopScreen.Run();
                    break;
                case MapNodeType.Shop:
                case MapNodeType.Trader:
                    TraderScreen.Run();
                    break;
                case MapNodeType.Mycologist:
                    MycologistScreen.Run();
                    break;
                case MapNodeType.BoneLord:
                    BoneLordScreen.Run();
                    break;
                case MapNodeType.CaveTrial:
                    CaveTrialScreen.Run();
                    break;
                case MapNodeType.CardChoice:
                    CardChoiceScreen.RunCommonCardReward("ВЫБЕРИ СУЩЕСТВО.");
                    break;
                case MapNodeType.CardChoiceCost:
                    CardChoiceScreen.RunCostChoice();
                    break;
                case MapNodeType.CardChoiceTribe:
                    CardChoiceScreen.RunTribeChoice();
                    break;
                case MapNodeType.Woodcarver:
                    WoodcarverPlayerScreen.Run();
                    break;
                case MapNodeType.Battle:
                case MapNodeType.EliteBattle:
                case MapNodeType.Boss:
                    RunBattleEvent(node);
                    break;
                case MapNodeType.NextLevel:
                    Game.LevelTransitionTriggered = true;
                    break;
            }
        }

        private static void RunBattleEvent(MapNode node)
        {
            Dialog_system.DialogueSystem.PrintDialogue("Карта на столе...");
            Thread.Sleep(500);

            BattleSystem.StartBattle(node.Type, node.Y);
            Console.Clear();

            if (ScaleSystem.Balance >= 5)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Победа.");
                Thread.Sleep(500);

                if (node.Type == MapNodeType.Boss)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Босс повержен.");
                    // === ВОССТАНОВЛЕНИЕ СВЕЧЕЙ ПОСЛЕ БОССА ===
                    Game.PlayerLives = 2;
                    // =========================================
                    Thread.Sleep(500);
                    CardChoiceScreen.RunRareCardReward("НАГРАДА ЗА БОССА");
                    Game.LevelTransitionTriggered = true;
                }
                else if (node.Type == MapNodeType.EliteBattle)
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Сильный враг повержен.");
                }
            }

            Thread.Sleep(1000);
        }

        private static void PerformLevelTransition()
        {
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);

            if (Game.IsEndlessRun)
            {
                int nextBiome = ((int)Game.CurrentBiome + 1) % 3;
                Game.CurrentBiome = (BiomeType)nextBiome;
                string bName = "ЛЕС";
                if (nextBiome == 1) bName = "БОЛОТА";
                if (nextBiome == 2) bName = "СНЕГА";
                Dialog_system.DialogueSystem.PrintDialogue($"Бесконечное путешествие... Впереди {bName}.");
            }
            else
            {
                switch (Game.CurrentBiome)
                {
                    case BiomeType.Forest:
                        Game.IsTutorial = false;
                        Game.CurrentBiome = BiomeType.Wetlands;
                        Dialog_system.DialogueSystem.PrintDialogue("Воздух становится тяжелым...");
                        Thread.Sleep(1000);
                        Dialog_system.DialogueSystem.PrintDialogue("Лес сменяется гнилью. Впереди БОЛОТА.");
                        Dialog_system.DialogueSystem.PrintDialogue("Рыбак ждет...");
                        break;
                    case BiomeType.Wetlands:
                        Game.CurrentBiome = BiomeType.Snow;
                        Dialog_system.DialogueSystem.PrintDialogue("Становится холодно...");
                        Thread.Sleep(1000);
                        Dialog_system.DialogueSystem.PrintDialogue("Вода замерзает. Впереди СНЕГА.");
                        Dialog_system.DialogueSystem.PrintDialogue("Охотник расставил капканы...");
                        break;
                    case BiomeType.Snow:
                        Game.CurrentBiome = BiomeType.Final;
                        Dialog_system.DialogueSystem.PrintDialogue("Ты видишь хижину вдалеке...");
                        Thread.Sleep(1000);
                        Dialog_system.DialogueSystem.PrintDialogue("ФИНАЛ БЛИЗОК.");
                        break;
                    case BiomeType.Final:
                        Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
                        Dialog_system.DialogueSystem.PrintDialogue("ЛЕШИЙ ПОВЕРЖЕН.");
                        Thread.Sleep(1500);
                        Dialog_system.DialogueSystem.PrintDialogue("Вспышка фотоаппарата ослепляет тебя...");
                        Thread.Sleep(3000);
                        Dialog_system.DialogueSystem.PrintDialogue("КОНЕЦ АКТА 1.");
                        Thread.Sleep(3000);
                        Environment.Exit(0);
                        break;
                }
            }

            Thread.Sleep(1500);
        }

        private static void GenerateBiomeBackground(int seed)
        {
            Random r = new Random(seed);
            int w = MapSettings.View.ScreenWidth;
            int h = MapSettings.View.ScreenHeight;

            string[] treeSprite, rockSprite, groundSprite;
            ConsoleColor treeColor, rockColor, groundColor;

            switch (Game.CurrentBiome)
            {
                case BiomeType.Wetlands:
                    treeSprite = SwampSprites.DeadTreeMedium;
                    rockSprite = SwampSprites.MudPile;
                    groundSprite = SwampSprites.WaterBits;
                    treeColor = ConsoleColor.Gray;
                    rockColor = ConsoleColor.DarkGreen;
                    groundColor = ConsoleColor.Cyan;
                    break;
                case BiomeType.Snow:
                    treeSprite = SnowSprites.Tree;
                    rockSprite = SnowSprites.Rock;
                    groundSprite = SnowSprites.Ground;
                    treeColor = ConsoleColor.Cyan;
                    rockColor = ConsoleColor.White;
                    groundColor = ConsoleColor.White;
                    break;
                case BiomeType.Final:
                    treeSprite = FinalSprites.Tree;
                    rockSprite = FinalSprites.Rock;
                    groundSprite = FinalSprites.Ground;
                    treeColor = ConsoleColor.DarkRed;
                    rockColor = ConsoleColor.Gray;
                    groundColor = ConsoleColor.Red;
                    break;
                default:
                    treeSprite = ForestSprites.TreeMedium;
                    rockSprite = ForestSprites.Mountain;
                    groundSprite = ForestSprites.Grass;
                    treeColor = MapSettings.Palette.ForestTree;
                    rockColor = MapSettings.Palette.ForestRock;
                    groundColor = MapSettings.Palette.ForestGrass;
                    break;
            }

            for (int i = 0; i < MapSettings.Forest.MountainsCount; i++)
                TryDrawSprite(r.Next(2, w - 5), r.Next(2, h - 5), rockSprite, rockColor);

            for (int i = 0; i < MapSettings.Forest.MediumTreesCount; i++)
                TryDrawSprite(r.Next(2, w - 2), r.Next(2, h - 2), treeSprite, treeColor);

            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                    if (!isOccupied[y, x] && displayBuffer[y, x].Symbol == " ")
                    {
                        if (r.Next(100) < MapSettings.Forest.GrassChance)
                        {
                            string symbol = groundSprite[r.Next(groundSprite.Length)];
                            displayBuffer[y, x].Symbol = symbol;
                            displayBuffer[y, x].Color = groundColor;
                        }
                    }
        }

        private static void RenderFullFrame(List<List<MapNode>> map, MapNode currentNode, int offset, int seed, MapNode highlightNode)
        {
            ClearBuffers();
            CalculateScreenCoordinates(map, offset);
            ReservePathAndNodes(map, offset);
            DrawPathLines(map, offset);
            GenerateBiomeBackground(seed);
            DrawNodes(map, currentNode, offset, highlightNode);
            DrawPlayerToken(currentNode, false);
            if (highlightNode != null) DrawPlayerToken(highlightNode, true);
            DrawBufferToConsole();
        }

        private static void DrawPlayerToken(MapNode node, bool isGhost)
        {
            if (node.ScreenY < 2 || node.ScreenY > MapSettings.View.ScreenHeight - 3) return;

            string[] sprite = MapSettings.PlayerToken.Sprite;
            int startX = node.ScreenX - (sprite[0].Length / 2);
            int startY = node.ScreenY - MapSettings.PlayerToken.VerticalOffset - 1;
            ConsoleColor color = isGhost ? MapSettings.PlayerToken.ColorGhost : MapSettings.PlayerToken.ColorNormal;

            for (int i = 0; i < sprite.Length; i++)
            {
                int py = startY + i;
                if (py > 0 && py < MapSettings.View.ScreenHeight - 1)
                {
                    for (int j = 0; j < sprite[i].Length; j++)
                    {
                        int px = startX + j;
                        if (px > 0 && px < MapSettings.View.ScreenWidth - 1 && sprite[i][j] != ' ')
                        {
                            displayBuffer[py, px].Symbol = sprite[i][j].ToString();
                            displayBuffer[py, px].Color = color;
                        }
                    }
                }
            }
        }

        private static void CalculateScreenCoordinates(List<List<MapNode>> map, int offset)
        {
            int endRow = Math.Min(map.Count, offset + MapSettings.View.VisibleRows + 3);
            for (int y = offset; y < endRow; y++)
                foreach (var node in map[y])
                {
                    node.ScreenX = 50 + ((node.X - (MapSettings.Generation.Lanes / 2)) * MapSettings.View.NodeStepX);
                    node.ScreenY = MapSettings.View.OffsetY - ((node.Y - offset) * MapSettings.View.NodeStepY);
                }
        }

        private static void ReservePathAndNodes(List<List<MapNode>> map, int offset)
        {
            int endRow = Math.Min(map.Count, offset + MapSettings.View.VisibleRows + 2);
            for (int y = offset; y < endRow; y++)
                foreach (var node in map[y])
                {
                    foreach (var child in node.Children)
                        DrawLineInternal(node.ScreenX, node.ScreenY, child.ScreenX, child.ScreenY + 1, true);

                    if (node.ScreenY >= 2 && node.ScreenY <= MapSettings.View.ScreenHeight - 3)
                        MarkAreaOccupied(node.ScreenX - 3, node.ScreenY - 1, 7, 3);
                }
        }

        private static void MarkAreaOccupied(int x, int y, int w, int h)
        {
            for (int i = y; i < y + h; i++)
                for (int j = x; j < x + w; j++)
                    if (i >= 0 && i < MapSettings.View.ScreenHeight && j >= 0 && j < MapSettings.View.ScreenWidth)
                        isOccupied[i, j] = true;
        }

        private static void DrawPathLines(List<List<MapNode>> map, int offset)
        {
            int endRow = Math.Min(map.Count, offset + MapSettings.View.VisibleRows + 2);
            for (int y = offset; y < endRow; y++)
                foreach (var node in map[y])
                    foreach (var child in node.Children)
                        DrawLineInternal(node.ScreenX, node.ScreenY, child.ScreenX, child.ScreenY + 1, false);
        }

        private static void DrawLineInternal(int x1, int y1, int x2, int y2, bool isReserve)
        {
            int steps = Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));
            if (steps == 0) return;

            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                int x = (int)(x1 + (x2 - x1) * t);
                int y = (int)(y1 + (y2 - y1) * t);

                if (x > 1 && x < MapSettings.View.ScreenWidth - 1 && y > 1 && y < MapSettings.View.ScreenHeight - 1)
                {
                    if (isReserve)
                    {
                        isOccupied[y, x] = true;
                        isOccupied[y, x - 1] = true;
                        isOccupied[y, x + 1] = true;
                    }
                    else
                    {
                        displayBuffer[y, x].Symbol = "■";
                        displayBuffer[y, x].Color = MapSettings.Palette.Path;
                    }
                }
            }
        }

        private static void DrawNodes(List<List<MapNode>> map, MapNode currentNode, int offset, MapNode highlightTarget)
        {
            int endRow = Math.Min(map.Count, offset + MapSettings.View.VisibleRows + 2);
            for (int y = offset; y < endRow; y++)
                foreach (var node in map[y])
                {
                    if (node.ScreenY < 2 || node.ScreenY > MapSettings.View.ScreenHeight - 3) continue;
                    bool isAccessible = currentNode.Children.Contains(node);
                    DrawSingleNode(node, (node == highlightTarget), isAccessible || (node == currentNode));
                }
        }

        private static void DrawSingleNode(MapNode node, bool highlight, bool accessible)
        {
            string[] sprite = GetSprite(node.Type);
            int startX = node.ScreenX - (sprite[0].Length / 2);
            ConsoleColor color = highlight
                ? MapSettings.Palette.NodeHighlight
                : (accessible ? MapSettings.Palette.GetNodeColor(node.Type) : MapSettings.Palette.PathInactive);

            for (int i = 0; i < sprite.Length; i++)
            {
                int py = node.ScreenY + i;
                if (py > 0 && py < MapSettings.View.ScreenHeight - 1)
                {
                    for (int j = 0; j < sprite[i].Length; j++)
                    {
                        int px = startX + j;
                        if (px >= 0 && px < MapSettings.View.ScreenWidth && sprite[i][j] != ' ')
                        {
                            displayBuffer[py, px].Symbol = sprite[i][j].ToString();
                            displayBuffer[py, px].Color = color;
                        }
                    }
                }
            }
        }

        private static bool TryDrawSprite(int x, int y, string[] sprite, ConsoleColor color)
        {
            for (int i = 0; i < sprite.Length; i++)
                for (int j = 0; j < sprite[i].Length; j++)
                    if (y + i >= MapSettings.View.ScreenHeight - 1 || x + j >= MapSettings.View.ScreenWidth - 1 ||
                        (sprite[i][j] != ' ' && isOccupied[y + i, x + j]))
                        return false;

            for (int i = 0; i < sprite.Length; i++)
                for (int j = 0; j < sprite[i].Length; j++)
                    if (sprite[i][j] != ' ')
                    {
                        displayBuffer[y + i, x + j].Symbol = sprite[i][j].ToString();
                        displayBuffer[y + i, x + j].Color = color;
                        isOccupied[y + i, x + j] = true;
                    }

            return true;
        }

        private static void ClearBuffers()
        {
            int h = MapSettings.View.ScreenHeight;
            int w = MapSettings.View.ScreenWidth;

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    displayBuffer[y, x].Symbol = " ";
                    displayBuffer[y, x].Color = ConsoleColor.Black;
                    isOccupied[y, x] = false;
                }

            ConsoleColor frameColor = ConsoleColor.Gray;

            for (int x = 0; x < w; x++)
            {
                displayBuffer[0, x].Symbol = "═";
                displayBuffer[0, x].Color = frameColor;
                isOccupied[0, x] = true;

                displayBuffer[h - 1, x].Symbol = "═";
                displayBuffer[h - 1, x].Color = frameColor;
                isOccupied[h - 1, x] = true;
            }

            for (int y = 0; y < h; y++)
            {
                displayBuffer[y, 0].Symbol = "║";
                displayBuffer[y, 0].Color = frameColor;
                isOccupied[y, 0] = true;

                displayBuffer[y, w - 1].Symbol = "║";
                displayBuffer[y, w - 1].Color = frameColor;
                isOccupied[y, w - 1] = true;
            }

            displayBuffer[0, 0].Symbol = "╔";
            displayBuffer[0, w - 1].Symbol = "╗";
            displayBuffer[h - 1, 0].Symbol = "╚";
            displayBuffer[h - 1, w - 1].Symbol = "╝";
        }

        private static void DrawBufferToConsole()
        {
            for (int y = 0; y < MapSettings.View.ScreenHeight; y++)
                for (int x = 0; x < MapSettings.View.ScreenWidth; x++)
                    Graphics.Write(x, y, displayBuffer[y, x].Symbol, displayBuffer[y, x].Color);

            Graphics.Display();
        }
    }
}