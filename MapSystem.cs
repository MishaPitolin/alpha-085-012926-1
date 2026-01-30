using System;
using System.Collections.Generic;

namespace alpha_073_011626
{
    // Перечисление всех типов узлов на карте
    public enum MapNodeType
    {
        Start,

        // Бои
        Battle,
        EliteBattle,
        Boss,

        // Усиления и Жертвы
        Sacrifice,  // Алтарь
        Fire,       // Костер
        Woodcarver, // Резчица тотемов
        Mycologist, // Грибники
        BoneLord,   // Костяной Лорд

        // Ресурсы и Торговля
        Trader,     // Торговка (обмен шкур)
        Trapper,    // Охотник (продажа шкур)
        Items,      // Рюкзак

        // ВЫБОР КАРТ
        CardChoice,      // Обычный выбор (???)
        CardChoiceCost,  // НОВОЕ: Выбор по цене (Кровь/Кости)
        CardChoiceTribe, // НОВОЕ: Выбор по племени (Волк/Птица...)

        CaveTrial,  // Пещера испытаний

        // Технические
        Shop,       // Legacy
        NextLevel,
        Random      // Заглушка
    }

    public class MapNode
    {
        public int X, Y;
        public int ScreenX, ScreenY;
        public MapNodeType Type;
        public List<MapNode> Children = new List<MapNode>();

        public MapNode(int x, int y, MapNodeType type)
        {
            X = x;
            Y = y;
            Type = type;
        }
    }
}