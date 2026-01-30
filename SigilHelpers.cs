using System;
using System.Collections.Generic;

namespace alpha_073_011626
{
    // Класс логики взаимодействия сигилов в бою
    public static class SigilLogic
    {
        public static void UpdateBoardStats(Card[] playerBoard, Card[] enemyBoard)
        {
            // Сброс атаки к базовой перед пересчетом (чтобы баффы не накапливались бесконечно каждый кадр)
            foreach (var card in playerBoard) if (!card.IsEmpty) card.DisplayAttack = card.Attack;
            foreach (var card in enemyBoard) if (!card.IsEmpty) card.DisplayAttack = card.Attack;

            // Обновляем динамические статы (например, Муравьев или Вожаков)
            BattleSystem.UpdateDynamicStats();
        }

        public static bool CanAttackDirectly(Card attacker, Card blocker)
        {
            // Если перед атакующим пусто - атака прямая
            if (blocker.IsEmpty) return true;

            // Если перед атакующим существо с "Подводный" (Waterborne), оно пропускает урон (ныряет)
            // Это соответствует механике "плавающих карт"
            if (blocker.HasAbility(Ability.Waterborne)) return true;

            // Если у атакующего "Полет" (Airborne)
            if (attacker.HasAbility(Ability.Airborne))
            {
                // Полет блокируется только другим Полетом или Прыжком (Mighty Leap)
                if (blocker.HasAbility(Ability.Airborne) || blocker.HasAbility(Ability.MightyLeap)) return false;
                return true;
            }

            // В остальных случаях атака идет в существо
            return false;
        }

        public static void OnCardDie(Card deadCard, int slotIndex, bool isPlayerCard)
        {
            // Перенаправляем в основную систему сигилов, передавая корректный индекс
            SigilSystem.OnCardDie(deadCard, slotIndex, isPlayerCard);
        }
    }

    // Класс для текстового описания способностей (используется при наведении или первом появлении)
    public static class AbilityDescriber
    {
        public static string GetDescription(Ability ability, string cardName)
        {
            string icon = AbilityInfo.GetIcon(ability);
            string prefix = $"{icon} {cardName.ToUpper()}.";
            switch (ability)
            {
                case Ability.Airborne: return $"{prefix} Полет. Бьет поверх существ.";
                case Ability.MightyLeap: return $"{prefix} Прыжок. Блокирует существ с Полетом.";
                case Ability.Deathtouch: return $"{prefix} Яд. Убивает сразу (кроме камня).";
                case Ability.Stinky: return $"{prefix} Вонючка. -1 атаки врагу напротив.";
                case Ability.BifurcatedStrike: return $"{prefix} Раздвоенный удар. Бьет влево и вправо.";
                case Ability.TrifurcatedStrike: return $"{prefix} Тройной удар.";
                case Ability.DoubleStrike: return $"{prefix} Двойной удар. Бьет дважды.";
                case Ability.SharpQuills: return $"{prefix} Шипы. 1 урон атакующему.";
                case Ability.Waterborne: return $"{prefix} Под водой. Враги атакуют мимо него.";
                case Ability.Sprinter: return $"{prefix} Бегун. Двигается в конце хода.";
                case Ability.Hefty: return $"{prefix} Толстяк. Толкает соседние карты.";
                case Ability.Burrower: return $"{prefix} Копатель. Прыгает под удар.";
                case Ability.Guardian: return $"{prefix} Страж. Прыгает под удар на пустую клетку.";
                case Ability.Unkillable: return $"{prefix} Бессмертие. Возвращается в руку.";
                case Ability.AntBased: return $"{prefix} Муравьи. Сила = кол-во муравьев.";
                case Ability.DamBuilder: return $"{prefix} Бобр. Создает плотины 0/2.";
                case Ability.RabbitHole: return $"{prefix} Нора. Дает кролика в руку.";
                case Ability.WorthySacrifice: return $"{prefix} Достойная жертва. Считается за 3 крови.";
                case Ability.ManyLives: return $"{prefix} 9 Жизней. Не умирает при жертве.";
                case Ability.Fecundity: return $"{prefix} Плодовитость. Копия карты в руку.";
                case Ability.Hoarder: return $"{prefix} Барахольщик. Поиск любой карты.";
                case Ability.BoneKing: return $"{prefix} Король костей. Дает 4 кости при смерти.";
                case Ability.Leader: return $"{prefix} Вожак. +1 атаки соседям.";
                case Ability.BeesWithin: return $"{prefix} Пчелы внутри. Дает пчелу при смерти.";
                case Ability.AntSpawner: return $"{prefix} Муравейник. Создает муравьев каждый ход.";
                case Ability.Bellist: return $"{prefix} Звонарь. Создает колокольчики.";
                case Ability.Fledgling: return $"{prefix} Детеныш. Вырастает в конце хода.";
                case Ability.CorpseEater: return $"{prefix} Трупоед. Играется из руки на место смерти.";
                case Ability.SteelTrap: return $"{prefix} Капкан. Убивает атакующего, дает шкуру.";
                case Ability.LooseTail: return $"{prefix} Хвост. Сбегает от удара, оставляя хвост.";
                case Ability.MadeOfStone: return $"{prefix} Камень. Иммунитет к Яду и Вонючке.";
                case Ability.FrozenAway: return $"{prefix} Заморожен. Освобождает существо при смерти.";
                case Ability.MoonStrike: return $"{prefix} Лунный удар. Атакует все слоты врага.";
                default: return "";
            }
        }
    }
}