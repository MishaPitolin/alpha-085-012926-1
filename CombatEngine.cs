using alpha_073_011626;
using System;
using System.Threading;
namespace alpha_073_011626
{
    public static class CombatEngine
    {
        public static void ResolveAttack(Card attacker, int slotIndex, bool isPlayerAttacking, Card[] opposingRow)
        {
            int damage = attacker.DisplayAttack;
            if (damage <= 0) return;

            Card target = opposingRow[slotIndex];
            bool directHit = SigilLogic.CanAttackDirectly(attacker, target);

            // 1. АТАКА ПО СУЩЕСТВУ
            if (!target.IsEmpty && target.Health > 0 && !directHit)
            {
                // -- РАСЧЕТ ИЗЛИШНЕГО УРОНА (БАЗОВАЯ МЕХАНИКА) --
                int overkillDamage = 0;
                if (target.Health < damage)
                {
                    overkillDamage = damage - target.Health;
                }
                // -----------------------------------------------

                // Проверка на смертельное касание (яд)
                bool instantKill = attacker.HasAbility(Ability.Deathtouch) && !target.HasAbility(Ability.MadeOfStone) && !target.HasAbility(Ability.Starvation);

                // ЛУНА ИММУННА К ЯДУ
                if (target.Type == CardType.TheMoon) instantKill = false;

                target.Health -= damage;
                if (instantKill) target.Health = 0;

                // Если это Луна, урон должен пройти по всем её частям (синхронизация здоровья)
                if (target.Type == CardType.TheMoon)
                {
                    SyncMoonHealth(target.Health);
                }

                // Эффекты при получении урона
                SigilSystem.OnCardTookDamage(target, attacker, slotIndex, opposingRow);

                // Ответный урон от Шипов
                if (target.HasAbility(Ability.SharpQuills))
                {
                    attacker.Health -= 1;
                    if (attacker.Health <= 0)
                    {
                        var attackerBoard = isPlayerAttacking ? BattleSystem.PlayerBoard : BattleSystem.EnemyBoard;
                        int attackerIndex = Array.IndexOf(attackerBoard, attacker);
                        HandleDeath(attacker, attackerIndex, attackerBoard, isPlayerAttacking);
                    }
                }

                // Если цель умерла
                if (target.Health <= 0)
                {
                    // Логика Капкана
                    if (target.HasAbility(Ability.SteelTrap))
                    {
                        Dialog_system.DialogueSystem.PrintDialogue("*ЩЕЛК*");
                        Thread.Sleep(300);
                        if (isPlayerAttacking)
                        {
                            int attackerIdx = Array.IndexOf(BattleSystem.PlayerBoard, attacker);
                            if (attackerIdx != -1) BattleSystem.PlayerBoard[attackerIdx] = Card.CreateEmpty();
                            Game.PlayerArm.Draw("шкура волка");
                        }
                        else
                        {
                            int attackerIdx = Array.IndexOf(BattleSystem.EnemyBoard, attacker);
                            if (attackerIdx != -1) BattleSystem.EnemyBoard[attackerIdx] = Card.CreateEmpty();
                        }
                        BattleSystem.Render();
                    }

                    // Обработка смерти основной цели
                    HandleDeath(target, slotIndex, opposingRow, !isPlayerAttacking);

                    // -- НАНЕСЕНИЕ ИЗЛИШНЕГО УРОНА --
                    // Луна не пропускает урон в очередь (она огромная), поэтому пробитие по ней не работает как обычно
                    if (overkillDamage > 0 && target.Type != CardType.TheMoon)
                    {
                        if (isPlayerAttacking)
                        {
                            Card queuedCard = BattleSystem.EnemyQueue[slotIndex];
                            if (!queuedCard.IsEmpty)
                            {
                                Thread.Sleep(200);
                                queuedCard.Health -= overkillDamage;
                                SigilSystem.OnCardTookDamage(queuedCard, attacker, slotIndex, BattleSystem.EnemyQueue);

                                if (queuedCard.Health <= 0)
                                {
                                    HandleDeath(queuedCard, slotIndex, BattleSystem.EnemyQueue, false);
                                    BattleSystem.Render();
                                }
                            }
                        }
                    }
                }
            }
            // 2. ПРЯМАЯ АТАКА (Если слот пустой)
            else
            {
                // ОСОБАЯ ЛОГИКА ЛУНЫ:
                // Если удар прямой (по игроку, так как карт нет), то урон всегда равен 1.
                if (attacker.Type == CardType.TheMoon)
                {
                    damage = 1;
                }

                AnimateTeeth(damage, isPlayerAttacking);
            }
        }

        // Синхронизация здоровья Луны во всех слотах, чтобы урон в одной части отображался везде
        private static void SyncMoonHealth(int newHealth)
        {
            for (int i = 0; i < 4; i++)
            {
                if (BattleSystem.EnemyBoard[i].Type == CardType.TheMoon)
                    BattleSystem.EnemyBoard[i].Health = newHealth;
                if (BattleSystem.EnemyQueue[i].Type == CardType.TheMoon)
                    BattleSystem.EnemyQueue[i].Health = newHealth;
            }
        }

        private static void AnimateTeeth(int amount, bool isPlayerDamage)
        {
            int startX = Layout.LeftZoneX + 18;
            int targetX = isPlayerDamage ? startX + 10 : startX - 10;
            int startY = 10;
            int endY = 18;

            for (int i = 0; i < amount; i++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    Graphics.Write(targetX, y, "▼", ConsoleColor.Yellow, ConsoleColor.Black);
                    Graphics.Display();
                    Thread.Sleep(20);

                    // Очищаем, используя прозрачность (Graphics.Write сделает это сам, если передать Black)
                    Graphics.Write(targetX, y, " ", ConsoleColor.Black, ConsoleColor.Black);
                }
                ScaleSystem.AddTooth(1, isPlayerDamage);
                BattleSystem.Render();
            }
        }

        private static void HandleDeath(Card card, int index, Card[] board, bool isPlayerOwner)
        {
            SigilLogic.OnCardDie(card, index, isPlayerOwner);

            // --- ИСПРАВЛЕНИЕ: ПОЛНАЯ ОЧИСТКА ЛУНЫ ---
            if (card.Type == CardType.TheMoon)
            {
                // Если умерла Луна, мы должны очистить ВСЕ слоты врага (и поле, и очередь)
                // так как Луна занимает их все.
                for (int i = 0; i < 4; i++)
                {
                    if (BattleSystem.EnemyBoard[i].Type == CardType.TheMoon)
                        BattleSystem.EnemyBoard[i] = Card.CreateEmpty();

                    if (BattleSystem.EnemyQueue[i].Type == CardType.TheMoon)
                        BattleSystem.EnemyQueue[i] = Card.CreateEmpty();
                }
                // Принудительно обновляем экран, чтобы убрать артефакты
                BattleSystem.Render();
                return;
            }
            // ----------------------------------------

            if (board != null && index >= 0 && index < 4 && board[index] == card)
            {
                board[index] = Card.CreateEmpty();
            }
        }
    }
}