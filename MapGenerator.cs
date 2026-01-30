using alpha_073_011626;
using System;
using System.Collections.Generic;
using System.Linq;

namespace alpha_073_011626
{
    public class MapGenerator
    {
        private static readonly Random Rng = new Random();

        // --- КОНФИГУРАЦИЯ ГЕНЕРАЦИИ ---
        private const int VIRTUAL_WIDTH = 5;
        private const int ROWS = 13; // Высота обычной карты

        private class PathWalker
        {
            public int X;
            public MapNode LastNode;
            public int ID;
        }

        public static List<List<MapNode>> GenerateMap()
        {
            // === СПЕЦИАЛЬНАЯ ГЕНЕРАЦИЯ ДЛЯ ФИНАЛА ===
            if (Game.CurrentBiome == BiomeType.Final)
            {
                return GenerateFinalLayout();
            }
            // ========================================

            // 1. Инициализация пустой сетки для обычной карты
            List<List<MapNode>> mapRows = new List<List<MapNode>>();
            for (int i = 0; i <= ROWS + 2; i++) mapRows.Add(new List<MapNode>());

            // 2. Создаем СТАРТ
            int centerX = VIRTUAL_WIDTH / 2;
            MapNode startNode = new MapNode(centerX, 0, MapNodeType.Start);
            mapRows[0].Add(startNode);

            // 3. Инициализация ходоков
            List<PathWalker> walkers = new List<PathWalker>
            {
                new PathWalker { X = Math.Max(0, centerX - 1), LastNode = startNode, ID = 1 },
                new PathWalker { X = centerX, LastNode = startNode, ID = 2 },
                new PathWalker { X = Math.Min(VIRTUAL_WIDTH - 1, centerX + 1), LastNode = startNode, ID = 3 }
            };

            // 4. ГЕНЕРАЦИЯ ПО РЯДАМ
            for (int y = 1; y < ROWS; y++)
            {
                Dictionary<int, MapNode> nodesInThisRow = new Dictionary<int, MapNode>();

                foreach (var walker in walkers.ToList())
                {
                    int move = Rng.Next(100);
                    int nextX = walker.X;

                    if (move < 20 && walker.X > 0) nextX--;
                    else if (move > 80 && walker.X < VIRTUAL_WIDTH - 1) nextX++;

                    walker.X = nextX;

                    MapNode currentNode;
                    if (nodesInThisRow.ContainsKey(nextX))
                    {
                        currentNode = nodesInThisRow[nextX];
                    }
                    else
                    {
                        MapNodeType type = ResolveEventType(y, walker.LastNode.Type, nodesInThisRow.Values.ToList());
                        currentNode = new MapNode(nextX, y, type);
                        nodesInThisRow.Add(nextX, currentNode);
                        mapRows[y].Add(currentNode);
                    }

                    if (!walker.LastNode.Children.Contains(currentNode))
                    {
                        walker.LastNode.Children.Add(currentNode);
                    }
                    walker.LastNode = currentNode;
                }

                // Ветвление
                if (walkers.Count < 3 && y < ROWS - 2)
                {
                    foreach (var node in nodesInThisRow.Values)
                    {
                        if (Rng.Next(100) < 15)
                        {
                            walkers.Add(new PathWalker { X = node.X, LastNode = node, ID = 99 });
                            break;
                        }
                    }
                }

                walkers.Clear();
                foreach (var node in nodesInThisRow.Values)
                {
                    walkers.Add(new PathWalker { X = node.X, LastNode = node });
                }
            }

            // 5. ФИНАЛ (Босс)
            MapNode bossNode = new MapNode(centerX, ROWS, MapNodeType.Boss);
            mapRows[ROWS].Add(bossNode);

            foreach (var node in mapRows[ROWS - 1])
            {
                node.Children.Add(bossNode);
            }

            // 6. ПЕРЕХОД
            MapNode nextLevel = new MapNode(centerX, ROWS + 1, MapNodeType.NextLevel);
            mapRows[ROWS + 1].Add(nextLevel);
            bossNode.Children.Add(nextLevel);

            return mapRows;
        }

        // === НОВЫЙ МЕТОД: ФИКСИРОВАННАЯ КАРТА ФИНАЛА ===
        private static List<List<MapNode>> GenerateFinalLayout()
        {
            List<List<MapNode>> rows = new List<List<MapNode>>();
            // Нам нужно всего 3 ряда событий + босс + финиш
            // Ряд 0: Старт
            // Ряд 1: События (Тотем, Алтарь, Костер)
            // Ряд 2: Босс (Леший)
            // Ряд 3: Конец

            for (int i = 0; i < 5; i++) rows.Add(new List<MapNode>());

            int centerX = VIRTUAL_WIDTH / 2;

            // 1. СТАРТ
            MapNode start = new MapNode(centerX, 0, MapNodeType.Start);
            rows[0].Add(start);

            // 2. СОБЫТИЯ (3 ПУТИ)
            // Левый: Тотем (Woodcarver) - X=0
            // Центр: Алтарь (Sacrifice) - X=2
            // Правый: Костер (Fire) - X=4

            MapNode leftNode = new MapNode(0, 1, MapNodeType.Woodcarver);
            MapNode centerNode = new MapNode(2, 1, MapNodeType.Sacrifice);
            MapNode rightNode = new MapNode(4, 1, MapNodeType.Fire);

            rows[1].Add(leftNode);
            rows[1].Add(centerNode);
            rows[1].Add(rightNode);

            // Соединяем старт со всеми тремя
            start.Children.Add(leftNode);
            start.Children.Add(centerNode);
            start.Children.Add(rightNode);

            // 3. БОСС (ЛЕШИЙ)
            // Ставим его чуть выше (Y=3), чтобы карта выглядела приятнее
            MapNode boss = new MapNode(centerX, 3, MapNodeType.Boss);
            rows[3].Add(boss);

            // Соединяем события с боссом
            leftNode.Children.Add(boss);
            centerNode.Children.Add(boss);
            rightNode.Children.Add(boss);

            // 4. КОНЕЦ
            MapNode end = new MapNode(centerX, 4, MapNodeType.NextLevel);
            rows[4].Add(end);
            boss.Children.Add(end);

            return rows;
        }

        private static MapNodeType ResolveEventType(int row, MapNodeType parentType, List<MapNode> neighbors)
        {
            if (row == 6 && !Game.IsTutorial)
            {
                if (!neighbors.Any(n => n.Type == MapNodeType.Trapper || n.Type == MapNodeType.Trader))
                    return Rng.Next(2) == 0 ? MapNodeType.Trapper : MapNodeType.Trader;
            }

            List<MapNodeType> bag = new List<MapNodeType>();

            bag.Add(MapNodeType.Battle);
            bag.Add(MapNodeType.Battle);
            bag.Add(MapNodeType.Battle);
            bag.Add(MapNodeType.CardChoice);
            bag.Add(MapNodeType.CardChoice);
            bag.Add(MapNodeType.Sacrifice);
            bag.Add(MapNodeType.Items);

            if (Rng.Next(100) < 30) bag.Add(MapNodeType.Fire);
            if (Rng.Next(100) < 20) bag.Add(MapNodeType.Woodcarver);
            if (Rng.Next(100) < 15) bag.Add(MapNodeType.Mycologist);
            if (Rng.Next(100) < 15) bag.Add(MapNodeType.CaveTrial);
            if (Rng.Next(100) < 10) bag.Add(MapNodeType.BoneLord);

            if (Rng.Next(100) < 25) bag.Add(MapNodeType.CardChoiceCost);
            if (Rng.Next(100) < 25) bag.Add(MapNodeType.CardChoiceTribe);

            if (row > 8) bag.Add(MapNodeType.EliteBattle);

            bag.RemoveAll(x => x == parentType);

            foreach (var neighbor in neighbors)
            {
                if (neighbor.Type != MapNodeType.Battle)
                    bag.RemoveAll(x => x == neighbor.Type);
            }

            if (bag.Count == 0) return MapNodeType.Battle;

            return bag[Rng.Next(bag.Count)];
        }
    }
}