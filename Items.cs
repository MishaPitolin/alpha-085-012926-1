using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace alpha_073_011626
{
    public enum ItemType
    {
        None,
        SquirrelBottle, // Склянка с белкой
        Pliers,         // Клещи (вырвать зуб)
        Scissors,       // Ножницы (разрезать карту врага)
        HoggyBank,      // Свинья-копилка (+4 кости)
        Hourglass,      // Песочные часы (пропуск хода врага)
        Fan,            // Веер (полет всем картам на ход)
        FrozenOpossum,  // Замерзший опоссум
        BlackGoat,      // Черная коза в банке
        Boulder,        // Булыжник в банке
        Dagger,         // Кинжал (Спец, +4 веса)
        Hook,           // Крюк рыболова (украсть карту)
        Lens            // Лупа (посмотреть колоду)
    }

    public static class ItemData
    {
        // Аски-арт предметов для инвентаря
        public static readonly Dictionary<ItemType, string[]> Art = new Dictionary<ItemType, string[]>
        {
            { ItemType.None, new string[] { @"  ___  ", @" |   | ", @" |   | ", @" |___| " } },
            { ItemType.SquirrelBottle, new string[] { @"  {-}  ", @" /(\_\ ", @" |('>| ", @" |___| " } },
            { ItemType.Pliers, new string[] { @"  { }  ", @"  / \  ", @" || || ", @" || || " } },
            { ItemType.Scissors, new string[] { @" O O ", @"  X  ", @" / \ ", @"/   \" } },
            { ItemType.HoggyBank, new string[] { @"  _  ", @" (o) ", @" (__)", @" ||||" } },
            { ItemType.Hourglass, new string[] { @" ____ ", @" \  / ", @"  )(  ", @" /__\ " } },
            { ItemType.Fan, new string[] { @"  __  ", @" /||\ ", @"/||||\", @"  \/  " } },
            { ItemType.FrozenOpossum, new string[] { @"  {-}  ", @" / /|\ ", @" |<')| ", @" |___| " } },
            { ItemType.BlackGoat, new string[] { @"  {-}  ", @" /x x\ ", @" |\./| ", @" |___| " } },
            { ItemType.Boulder, new string[] { @"  {-}  ", @" / _ \ ", @" ||_\| ", @" |___| " } },
            { ItemType.Dagger, new string[] { @"   |   ", @"   |   ", @"  -+-  ", @"   |   " } },
            { ItemType.Hook, new string[] { @"    _  ", @"    O  ", @"    |  ", @"  \_/  " } },
            { ItemType.Lens, new string[] { @"   _   ", @"  (o)  ", @"   |   ", @"   |   " } }
        };

        public static string GetName(ItemType type)
        {
            switch (type)
            {
                case ItemType.SquirrelBottle: return "БЕЛКА";
                case ItemType.Pliers: return "КЛЕЩИ";
                case ItemType.Scissors: return "НОЖНИЦЫ";
                case ItemType.HoggyBank: return "КОПИЛКА";
                case ItemType.Hourglass: return "ЧАСЫ";
                case ItemType.Fan: return "ВЕЕР";
                case ItemType.FrozenOpossum: return "ОПОССУМ";
                case ItemType.BlackGoat: return "КОЗА";
                case ItemType.Boulder: return "БУЛЫЖНИК";
                case ItemType.Dagger: return "КИНЖАЛ";
                case ItemType.Hook: return "КРЮК";
                case ItemType.Lens: return "ЛУПА";
                default: return "ПУСТО";
            }
        }

        public static void Use(ItemType type)
        {
            switch (type)
            {
                case ItemType.SquirrelBottle:
                    Dialog_system.DialogueSystem.PrintDialogue("Белка в бутылке. Всегда полезно.");
                    Game.PlayerArm.Draw("белка");
                    break;

                case ItemType.Pliers:
                    Dialog_system.DialogueSystem.PrintDialogue("Вырываешь зуб... +1 вес.");
                    ScaleSystem.Balance += 1;
                    ScaleSystem.RenderScales();
                    Graphics.Display();
                    break;

                case ItemType.Scissors:
                    Dialog_system.DialogueSystem.PrintDialogue("Выбери карту врага, чтобы разрезать.");
                    // isEnemySelection = true, чтобы выбирать из верхнего ряда
                    int slot = InputSystem.SelectBoardSlot(
                        GetVisualQueue(), BattleSystem.EnemyBoard, BattleSystem.PlayerBoard,
                        "ВЫБЕРИ ЦЕЛЬ", null, true);

                    if (slot != -1 && !BattleSystem.EnemyBoard[slot].IsEmpty)
                    {
                        // Просто удаляем карту врага
                        BattleSystem.EnemyBoard[slot] = Card.CreateEmpty();
                        BattleSystem.Render();
                        Dialog_system.DialogueSystem.PrintDialogue("Карта разрезана.");
                    }
                    else
                    {
                        Dialog_system.DialogueSystem.PrintDialogue("Там пусто или ты передумал.");
                        // Возвращаем предмет, если не использовали (упрощение)
                        // В реальной игре предмет тратится, но здесь можно сделать soft lock prevention
                        // Но по текущей логике BattleSystem предмет уже удален из списка.
                        // Можно добавить логику возврата, если слот -1.
                        // Для простоты считаем, что ножницы ломаются при неудаче.
                    }
                    break;

                case ItemType.HoggyBank:
                    Dialog_system.DialogueSystem.PrintDialogue("Разбиваешь копилку. +4 кости.");
                    Game.Bones += 4;
                    BattleSystem.Render();
                    break;

                case ItemType.Hourglass:
                    Dialog_system.DialogueSystem.PrintDialogue("Пески времени замирают. Леший пропускает ход.");
                    BattleSystem.SkipEnemyTurn = true;
                    break;

                case ItemType.Fan:
                    Dialog_system.DialogueSystem.PrintDialogue("Ветер поднимает твоих существ. Они летят.");
                    foreach (var c in BattleSystem.PlayerBoard)
                    {
                        // Даем полет всем, у кого его нет.
                        // Это временный эффект, по-хорошему надо бы снимать его в конце хода,
                        // но в рамках консольной версии можно оставить навсегда или до смерти.
                        // В оригинале действует 1 ход. Здесь для простоты навсегда.
                        if (!c.IsEmpty && !c.HasAbility(Ability.Airborne))
                            c.Abilities.Add(Ability.Airborne);
                    }
                    BattleSystem.Render();
                    break;

                case ItemType.FrozenOpossum:
                    Dialog_system.DialogueSystem.PrintDialogue("Опоссум во льду.");
                    Game.PlayerArm.Draw("замерзший опоссум");
                    BattleSystem.Render();
                    break;

                case ItemType.BlackGoat:
                    Dialog_system.DialogueSystem.PrintDialogue("Черная коза. Кровавая жертва.");
                    Game.PlayerArm.Draw("черная коза");
                    BattleSystem.Render();
                    break;

                case ItemType.Boulder:
                    Dialog_system.DialogueSystem.PrintDialogue("Просто камень.");
                    Game.PlayerArm.Draw("булыжник");
                    BattleSystem.Render();
                    break;

                case ItemType.Dagger:
                    Dialog_system.DialogueSystem.PrintDialogue("Вырезаешь глаз... +4 веса.");
                    ScaleSystem.Balance += 4;
                    ScaleSystem.RenderScales();
                    Graphics.Display();
                    break;

                case ItemType.Hook:
                    Dialog_system.DialogueSystem.PrintDialogue("Крюк рыболова. Тяни.");
                    int hSlot = InputSystem.SelectBoardSlot(
                        GetVisualQueue(), BattleSystem.EnemyBoard, BattleSystem.PlayerBoard,
                        "УКРАСТЬ КАРТУ ВРАГА", null, true);

                    if (hSlot != -1 && !BattleSystem.EnemyBoard[hSlot].IsEmpty)
                    {
                        if (BattleSystem.PlayerBoard[hSlot].IsEmpty)
                        {
                            // Перетягиваем карту на свою сторону
                            BattleSystem.PlayerBoard[hSlot] = BattleSystem.EnemyBoard[hSlot];
                            BattleSystem.EnemyBoard[hSlot] = Card.CreateEmpty();
                            BattleSystem.Render();
                            Dialog_system.DialogueSystem.PrintDialogue("Моё!");
                        }
                        else
                        {
                            Dialog_system.DialogueSystem.PrintDialogue("Твоё поле занято. Крюк соскочил.");
                        }
                    }
                    else
                    {
                        Dialog_system.DialogueSystem.PrintDialogue("Там ничего нет.");
                    }
                    break;

                case ItemType.Lens:
                    Dialog_system.DialogueSystem.PrintDialogue("Я вижу всё.");
                    BattleSystem.SearchDeckAndDraw();
                    break;
            }
        }

        private static object[] GetVisualQueue()
        {
            object[] q = new object[4];
            if (BattleSystem.EnemyQueue == null) { for (int i = 0; i < 4; i++) q[i] = "стрелка"; return q; }
            for (int i = 0; i < 4; i++) q[i] = (BattleSystem.EnemyQueue[i] == null || BattleSystem.EnemyQueue[i].IsEmpty) ? "стрелка" : (object)BattleSystem.EnemyQueue[i];
            return q;
        }
    }
}