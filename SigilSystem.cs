using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
namespace alpha_073_011626
{
    public static class SigilSystem
    {
        // --- СОБЫТИЯ ПРИ РАЗЫГРЫВАНИИ ---
        public static void OnCardPlayed(Card card, int slotIndex)
        {
            if (card.HasAbility(Ability.RabbitHole))
                Game.PlayerArm.Draw("кролик");

            if (card.HasAbility(Ability.PackRat))
            {
                if (Game.Items.Count < Game.MaxItems)
                {
                    // Получаем все возможные предметы
                    var allItems = Enum.GetValues(typeof(ItemType)).Cast<ItemType>().ToList();

                    // Фильтруем: не None, не Крюк, не Кинжал (слишком редко)
                    var validItems = allItems.Where(i => i != ItemType.None && i != ItemType.Hook && i != ItemType.Dagger && i != ItemType.Lens).ToList();

                    if (validItems.Count > 0)
                    {
                        ItemType newItem = validItems[new Random().Next(validItems.Count)];
                        Game.AddItem(newItem);
                        Dialog_system.DialogueSystem.PrintDialogue($"Крыса нашла {ItemData.GetName(newItem)}!");
                        Game.RenderItems(); // Обновляем визуал
                    }
                }
                else
                {
                    Dialog_system.DialogueSystem.PrintDialogue("Рюкзак полон. Крыса ничего не нашла.");
                }
            }

                if (card.HasAbility(Ability.DamBuilder))
                SpawnAdjacent(slotIndex, "плотина");

            if (card.HasAbility(Ability.Bellist))
                SpawnAdjacent(slotIndex, "колокольчик");

            if (card.HasAbility(Ability.Fecundity))
            {
                Card copy = Card.CreateFromName(card.Name);
                Game.PlayerArm.Cards.Add(copy);
            }

            if (card.HasAbility(Ability.Hoarder))
                BattleSystem.SearchDeckAndDraw();
        }

        private static void SpawnAdjacent(int centerSlot, string cardName)
        {
            if (centerSlot > 0 && BattleSystem.PlayerBoard[centerSlot - 1].IsEmpty)
                BattleSystem.PlayerBoard[centerSlot - 1] = Card.CreateFromName(cardName);

            if (centerSlot < 3 && BattleSystem.PlayerBoard[centerSlot + 1].IsEmpty)
                BattleSystem.PlayerBoard[centerSlot + 1] = Card.CreateFromName(cardName);
        }

        // --- ОБНОВЛЕНИЕ СТАТОВ ---
        public static void UpdatePassiveStats(Card[] myBoard, Card[] oppBoard)
        {
            // ФАЗА 1: БАФФЫ (Увеличение статов)
            for (int i = 0; i < 4; i++)
            {
                Card card = myBoard[i];
                if (card.IsEmpty) continue;

                // Муравьи: Сила равна количеству муравьев
                if (card.HasAbility(Ability.AntBased))
                {
                    int antCount = 0;
                    foreach (var c in myBoard)
                        if (!c.IsEmpty && c.HasAbility(Ability.AntBased)) antCount++;
                    card.DisplayAttack = antCount;
                }

                // Вожак: +1 атаки соседям
                if (card.HasAbility(Ability.Leader))
                {
                    if (i > 0 && !myBoard[i - 1].IsEmpty) myBoard[i - 1].DisplayAttack += 1;
                    if (i < 3 && !myBoard[i + 1].IsEmpty) myBoard[i + 1].DisplayAttack += 1;
                }
            }

            // ФАЗА 2: ДЕБАФФЫ (Уменьшение статов)
            for (int i = 0; i < 4; i++)
            {
                Card card = myBoard[i];
                if (card.IsEmpty) continue;

                // Вонючка: -1 атаки врагу напротив
                if (card.HasAbility(Ability.Stinky))
                {
                    Card opp = oppBoard[i];
                    // ДОБАВЛЕНО: Проверка на Starvation (Голод)
                    if (!opp.IsEmpty && !opp.HasAbility(Ability.MadeOfStone) && !opp.HasAbility(Ability.Starvation))
                    {
                        opp.DisplayAttack = Math.Max(0, opp.DisplayAttack - 1);
                    }
                }
            }
        }

        public static List<int> GetAttackTargets(Card attacker, int slotIndex)
        {
            List<int> targets = new List<int>();

            if (attacker.HasAbility(Ability.MoonStrike))
            {
                // ЛОГИКА ЛУНЫ: Атакует только занятые слоты игрока
                bool hasTargets = false;

                // Проверяем поле противника (для Луны это игрок)
                // MoonStrike только у врага (обычно). Проверяем PlayerBoard.
                for (int i = 0; i < 4; i++)
                {
                    if (!BattleSystem.PlayerBoard[i].IsEmpty)
                    {
                        targets.Add(i);
                        hasTargets = true;
                    }
                }

                // Если карт нет, атакует 1 раз (например, в слот 0) для нанесения урона
                if (!hasTargets)
                {
                    targets.Add(0);
                }

                return targets;
            }

            if (attacker.HasAbility(Ability.TrifurcatedStrike))
            {
                targets.Add(slotIndex - 1);
                targets.Add(slotIndex);
                targets.Add(slotIndex + 1);
            }
            else if (attacker.HasAbility(Ability.BifurcatedStrike))
            {
                targets.Add(slotIndex - 1);
                targets.Add(slotIndex + 1);
            }
            else if (attacker.HasAbility(Ability.DoubleStrike))
            {
                targets.Add(slotIndex);
                targets.Add(slotIndex);
            }
            else
            {
                targets.Add(slotIndex);
            }

            return targets;
        }

        public static int CheckDefenderMove(int targetSlot, Card[] defenders)
        {
            if (defenders[targetSlot].IsEmpty)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (i == targetSlot) continue;
                    Card candidate = defenders[i];

                    if (!candidate.IsEmpty)
                    {
                        if (candidate.HasAbility(Ability.Burrower) || candidate.HasAbility(Ability.Guardian))
                        {
                            defenders[targetSlot] = candidate;
                            defenders[i] = Card.CreateEmpty();

                            BattleSystem.Render();
                            Dialog_system.DialogueSystem.PrintDialogue($"{candidate.Name} защищает!");
                            Thread.Sleep(300);

                            return targetSlot;
                        }
                    }
                }
            }
            return targetSlot;
        }

        public static void OnCardDie(Card deadCard, int slotIndex, bool isPlayerCard)
        {
            if (deadCard.IsEmpty) return;

            if (deadCard.Type == CardType.StrangeFrog)
            {
                Dialog_system.DialogueSystem.PrintDialogue("Лягушка раскрывает свою сущность...");
                Card trap = Card.CreateFromName("прыгающая ловушка");

                if (isPlayerCard) BattleSystem.PlayerBoard[slotIndex] = trap;
                else BattleSystem.EnemyBoard[slotIndex] = trap;

                BattleSystem.Render();
                Thread.Sleep(500);
                return;
            }

            if (deadCard.Type == CardType.BaitBucket || deadCard.Name.ToUpper() == "ПРИМАНКА")
            {
                Dialog_system.DialogueSystem.PrintDialogue("ХОРОШАЯ РЫБКА...");
                Card shark = Card.CreateFromName("акула");
                if (isPlayerCard) BattleSystem.PlayerBoard[slotIndex] = shark;
                else BattleSystem.EnemyBoard[slotIndex] = shark;
                BattleSystem.Render();
                Thread.Sleep(500);
                return;
            }

            if (deadCard.HasAbility(Ability.FrozenAway))
            {
                Card released = Card.CreateFromName("опоссум");
                if (isPlayerCard) BattleSystem.PlayerBoard[slotIndex] = released;
                else BattleSystem.EnemyBoard[slotIndex] = released;
                BattleSystem.Render();
                return;
            }

            int bonesToAdd = deadCard.HasAbility(Ability.BoneKing) ? 4 : 1;
            if (isPlayerCard) Game.Bones += bonesToAdd;

            if (deadCard.HasAbility(Ability.Unkillable))
            {
                if (deadCard.Name.ToUpper() == "УРОБОРОС")
                {
                    Game.OuroborosAttack += 1;
                    Game.OuroborosHealth += 1;
                    Dialog_system.DialogueSystem.PrintDialogue("Уроборос становится сильнее...");
                }

                Card copy = Card.CreateFromName(deadCard.Name);
                if (deadCard.Name.ToUpper() != "УРОБОРОС")
                {
                    copy.Abilities = new List<Ability>(deadCard.Abilities);
                    Card baseDef = Card.CreateFromName(deadCard.Name);
                    copy.Health = baseDef.Health;
                    copy.Attack = baseDef.Attack;
                }

                if (isPlayerCard) Game.PlayerArm.Cards.Add(copy);
                else BattleSystem.LeshyAI_AddSpecificCardToQueue(deadCard.Name);
            }

            if (deadCard.HasAbility(Ability.BeesWithin))
            {
                Card bee = Card.CreateFromName("пчела");
                if (isPlayerCard) Game.PlayerArm.Cards.Add(bee);
                else BattleSystem.LeshyAI_AddSpecificCardToQueue("пчела");
            }

            if (deadCard.Name.ToUpper() == "МУЛ")
            {
                Dialog_system.DialogueSystem.PrintDialogue("МУЛ ПОВЕРЖЕН!");
                if (!isPlayerCard)
                {
                    Game.PlayerArm.Draw("волк");
                    Game.PlayerArm.Draw("белка");
                }
            }

            if (isPlayerCard)
            {
                var hand = Game.PlayerArm.Cards;
                for (int i = 0; i < hand.Count; i++)
                {
                    if (hand[i].HasAbility(Ability.CorpseEater))
                    {
                        Card eater = hand[i];
                        hand.RemoveAt(i);
                        BattleSystem.PlayerBoard[slotIndex] = eater;
                        BattleSystem.Render();
                        Dialog_system.DialogueSystem.PrintDialogue($"{eater.Name} пожирает труп!");
                        break;
                    }
                }
            }
        }

        public static void ResolveEndOfTurn(Card[] board, bool isPlayerTurn)
        {
            for (int i = 0; i < 4; i++)
            {
                if (!board[i].IsEmpty && board[i].HasAbility(Ability.AntSpawner))
                {
                    int target = -1;
                    if (i < 3 && board[i + 1].IsEmpty) target = i + 1;
                    else if (i > 0 && board[i - 1].IsEmpty) target = i - 1;

                    if (target != -1)
                    {
                        board[target] = Card.CreateFromName("муравей");
                        BattleSystem.Render();
                        Thread.Sleep(200);
                    }
                }
            }

            for (int i = 0; i < 4; i++)
            {
                if (!board[i].IsEmpty && board[i].HasAbility(Ability.Starvation))
                {
                    board[i].Attack += 1;
                    board[i].Health += 1;
                    board[i].DisplayAttack = board[i].Attack; // Обновляем отображение
                    Dialog_system.DialogueSystem.PrintDialogue("Голод усиливается...");
                }
            }

            HashSet<Card> movedCards = new HashSet<Card>();

            if (isPlayerTurn)
            {
                for (int i = 3; i >= 0; i--) TryProcessMovement(i, board, 1, movedCards);
            }
            else
            {
                for (int i = 0; i < 4; i++) TryProcessMovement(i, board, -1, movedCards);
            }

            for (int i = 0; i < 4; i++)
            {
                Card c = board[i];
                if (!c.IsEmpty && c.HasAbility(Ability.Fledgling))
                {
                    PerformEvolution(c);
                    BattleSystem.Render();
                }
            }
        }

        private static void TryProcessMovement(int idx, Card[] board, int defaultDir, HashSet<Card> movedCards)
        {
            Card card = board[idx];
            if (card.IsEmpty) return;
            if (movedCards.Contains(card)) return;

            bool isSprinter = card.HasAbility(Ability.Sprinter) || card.Type == CardType.Mule;
            bool isHefty = card.HasAbility(Ability.Hefty);

            if (!isSprinter && !isHefty) return;

            bool moved = TryMoveSingleStep(idx, board, defaultDir, isSprinter, isHefty);
            if (!moved)
            {
                moved = TryMoveSingleStep(idx, board, -defaultDir, isSprinter, isHefty);
            }

            if (moved) movedCards.Add(card);
        }

        private static bool TryMoveSingleStep(int currentIdx, Card[] board, int dir, bool isSprinter, bool isHefty)
        {
            int targetIdx = currentIdx + dir;
            if (targetIdx < 0 || targetIdx > 3) return false;

            if (isSprinter)
            {
                if (board[targetIdx].IsEmpty)
                {
                    board[targetIdx] = board[currentIdx];
                    board[currentIdx] = Card.CreateEmpty();
                    BattleSystem.Render();
                    Thread.Sleep(350);
                    return true;
                }
            }
            else if (isHefty)
            {
                if (board[targetIdx].IsEmpty)
                {
                    board[targetIdx] = board[currentIdx];
                    board[currentIdx] = Card.CreateEmpty();
                    BattleSystem.Render();
                    Thread.Sleep(350);
                    return true;
                }
                else
                {
                    int pushIdx = targetIdx + dir;
                    if (pushIdx >= 0 && pushIdx <= 3 && board[pushIdx].IsEmpty)
                    {
                        board[pushIdx] = board[targetIdx];
                        board[targetIdx] = board[currentIdx];
                        board[currentIdx] = Card.CreateEmpty();
                        BattleSystem.Render();
                        Thread.Sleep(350);
                        return true;
                    }
                }
            }
            return false;
        }

        private static void PerformEvolution(Card c)
        {
            if (c.Name.ToUpper().Contains("ВОЛЧОНОК"))
            {
                ReplaceCardData(c, "ВОЛК", 2, 1);
                Dialog_system.DialogueSystem.PrintDialogue("Волчонок вырос.");
            }
            else if (c.Name.ToUpper().Contains("ЛИЧИНКА"))
            {
                ReplaceCardData(c, "куколка", 0, 0);
                Dialog_system.DialogueSystem.PrintDialogue("Личинка окуклилась.");
            }
            else if (c.Name.ToUpper().Contains("КУКОЛКА"))
            {
                ReplaceCardData(c, "человек мотылек", 0, 0);
                Dialog_system.DialogueSystem.PrintDialogue("Человек-мотылек пробудился!");
            }
            else
            {
                c.Attack += 1;
                c.Health += 2;
                c.DisplayAttack = c.Attack;
                c.Abilities.Remove(Ability.Fledgling);
            }
        }

        private static void ReplaceCardData(Card target, string newName, int atkBonus, int hpBonus)
        {
            List<Ability> oldSigils = new List<Ability>(target.Abilities);
            oldSigils.Remove(Ability.Fledgling);

            Card newData = Card.CreateFromName(newName);

            target.Type = newData.Type;
            target.Name = newData.Name;

            if (atkBonus == 0 && hpBonus == 0)
            {
                target.Attack = newData.Attack;
                target.Health = newData.Health;
            }
            else
            {
                target.Attack += atkBonus;
                target.Health += hpBonus;
            }

            target.DisplayAttack = target.Attack;
            target.Rarity = newData.Rarity;
            target.Tribe = newData.Tribe;

            target.Abilities = new List<Ability>(newData.Abilities);
            foreach (var sigil in oldSigils)
            {
                if (!target.Abilities.Contains(sigil))
                {
                    target.Abilities.Add(sigil);
                }
            }
        }

        public static void OnCardTookDamage(Card victim, Card attacker, int slotIndex, Card[] victimBoard)
        {
            if (victim.HasAbility(Ability.LooseTail) && !victim.IsEmpty)
            {
                int target = -1;
                if (slotIndex < 3 && victimBoard[slotIndex + 1].IsEmpty) target = slotIndex + 1;
                else if (slotIndex > 0 && victimBoard[slotIndex - 1].IsEmpty) target = slotIndex - 1;

                if (target != -1)
                {
                    Card tail = Card.CreateFromName("хвост");
                    victimBoard[target] = victim;
                    victimBoard[slotIndex] = tail;

                    Dialog_system.DialogueSystem.PrintDialogue($"{victim.Name} отбрасывает хвост!");
                    BattleSystem.Render();
                    Thread.Sleep(300);
                }
            }
        }
    }
}