using System;

namespace alpha_073_011626
{
    public static class MapSettings
    {
        public static class Generation
        {
            // Lanes = 5 для генерации путей (достаточно для вариативности)
            public const int Lanes = 5;
        }
        public static class Balance
        {
            public const int MaxBattlesOnMap = 12;
        }
        public static class PlayerToken
        {
            public static readonly string[] Sprite = { @"  O  ", @" ( ) " };
            public const ConsoleColor ColorNormal = ConsoleColor.White;
            public const ConsoleColor ColorGhost = ConsoleColor.White;
            public const int VerticalOffset = 1;
        }
        public static class View
        {
            public const int ScreenWidth = 115;
            public const int ScreenHeight = 40;
            public const int VisibleRows = 5;
            public const int NodeStepY = 6;
            public const int NodeStepX = 16;
            public const int OffsetY = 32;
        }
        public static class Forest
        {
            public const int SmallTreeChance = 5;
            public const int GrassChance = 8;
            public const int MountainsCount = 6;
            public const int LargeTreesCount = 10;
            public const int MediumTreesCount = 15;
        }
        public static class Palette
        {
            public static ConsoleColor Path = ConsoleColor.DarkYellow;
            public static ConsoleColor ForestTree = ConsoleColor.DarkGreen;
            public static ConsoleColor ForestRock = ConsoleColor.White;
            public static ConsoleColor ForestGrass = ConsoleColor.Gray;

            public const ConsoleColor PathInactive = ConsoleColor.Gray;
            public const ConsoleColor NodeHighlight = ConsoleColor.White;

            public static void ApplyBiomeColors(BiomeType biome)
            {
                switch (biome)
                {
                    case BiomeType.Wetlands:
                        Path = ConsoleColor.Cyan;
                        ForestTree = ConsoleColor.DarkYellow;
                        ForestRock = ConsoleColor.White;
                        ForestGrass = ConsoleColor.Green;
                        break;
                    case BiomeType.Snow:
                        Path = ConsoleColor.White;
                        ForestTree = ConsoleColor.Cyan;
                        ForestRock = ConsoleColor.Blue;
                        ForestGrass = ConsoleColor.White;
                        break;
                    case BiomeType.Final:
                        Path = ConsoleColor.Magenta;
                        ForestTree = ConsoleColor.DarkMagenta;
                        ForestRock = ConsoleColor.Gray;
                        ForestGrass = ConsoleColor.Magenta;
                        break;
                    default:
                        Path = ConsoleColor.DarkYellow;
                        ForestTree = ConsoleColor.DarkGreen;
                        ForestRock = ConsoleColor.Gray;
                        ForestGrass = ConsoleColor.Gray;
                        break;
                }
            }

            public static ConsoleColor GetNodeColor(MapNodeType type)
            {
                switch (type)
                {
                    case MapNodeType.Battle: return ConsoleColor.Red;
                    case MapNodeType.EliteBattle: return ConsoleColor.DarkRed;
                    case MapNodeType.Sacrifice: return ConsoleColor.White;
                    case MapNodeType.Fire: return ConsoleColor.DarkYellow;
                    case MapNodeType.Trader: return ConsoleColor.Blue;
                    case MapNodeType.Shop: return ConsoleColor.Blue;
                    case MapNodeType.CardChoice: return ConsoleColor.Cyan;

                    case MapNodeType.CardChoiceCost: return ConsoleColor.Red;
                    case MapNodeType.CardChoiceTribe: return ConsoleColor.Green;

                    case MapNodeType.Items: return ConsoleColor.DarkYellow;
                    case MapNodeType.Woodcarver: return ConsoleColor.White;
                    case MapNodeType.Boss: return ConsoleColor.DarkRed;
                    case MapNodeType.Start: return ConsoleColor.White;
                    case MapNodeType.NextLevel: return ConsoleColor.Gray;
                    case MapNodeType.Trapper: return ConsoleColor.Blue;
                    case MapNodeType.BoneLord: return ConsoleColor.DarkRed;
                    case MapNodeType.CaveTrial: return ConsoleColor.DarkMagenta;
                    case MapNodeType.Mycologist: return ConsoleColor.Green;
                    default: return ConsoleColor.Gray;
                }
            }
        }
    }
}