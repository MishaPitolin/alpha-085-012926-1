using System;
using System.Collections.Generic;
using System.Linq;

namespace alpha_073_011626
{
    public class CardConfig
    {
        public static List<string> GetRandomCards(int count, CardRarity? rarityFilter = null)
        {
            List<string> pool;
            if (rarityFilter == CardRarity.Rare)
            {
                // Берем список всех редких карт
                pool = new List<string>(RareCards);

                // Фильтруем: оставляем только те, которых нет в списке полученных
                // Это гарантирует уникальность легендарок
                var availableRares = pool
                    .Where(card => !Game.ObtainedRareCards.Contains(card))
                    .ToList();

                // Если есть доступные уникальные карты, используем их
                // Если игрок собрал ВСЕ редкие карты, используем полный пул (начнутся повторки)
                if (availableRares.Count > 0)
                {
                    pool = availableRares;
                }
            }
            else if (rarityFilter == CardRarity.Common)
            {
                pool = new List<string>(CommonCards);
            }
            else
            {
                pool = new List<string>(DraftableCards);
            }

            List<string> result = new List<string>();
            Random rnd = new Random();
            int attempts = 0;

            // Защита от бесконечного цикла, если пул пуст
            if (pool.Count == 0) return result;

            while (result.Count < count && pool.Count > 0 && attempts < 1000)
            {
                attempts++;
                int index = rnd.Next(pool.Count);
                string pickedName = pool[index];
                if (CardDefinitions.ContainsKey(pickedName))
                {
                    Card check = CreateCard(pickedName);
                    if (check.Type != CardType.Empty)
                        result.Add(pickedName);
                }
                // Удаляем из временного пула, чтобы в одной выборке (например из 3 карт) не было двух одинаковых
                pool.RemoveAt(index);
            }

            return result;
        }

        public static string GetCardByCost(int costType)
        {
            var pool = CardDefinitions.Values.Where(d =>
                DraftableCards.Any(draftName =>
                    draftName.Equals(d.Name, StringComparison.OrdinalIgnoreCase)) &&
                !d.Name.StartsWith("ШКУРА", StringComparison.OrdinalIgnoreCase)
            );

            IEnumerable<CardDefinition> filtered = null;

            switch (costType)
            {
                case 0:
                    filtered = pool.Where(d => d.BloodCost == 0 && d.Cost == 0);
                    break;
                case 1:
                    filtered = pool.Where(d => d.BloodCost == 1);
                    break;
                case 2:
                    filtered = pool.Where(d => d.BloodCost == 2);
                    break;
                case 3:
                    filtered = pool.Where(d => d.BloodCost >= 3);
                    break;
                case 4:
                    filtered = pool.Where(d => d.Cost > 0);
                    break;
            }

            var list = filtered != null ? filtered.ToList() : new List<CardDefinition>();
            if (list.Count == 0) list = pool.ToList();

            // --- ИСПРАВЛЕНИЕ БАГА: БОЛЬШЕ НИКАКИХ БЕЛОК В КОЛОДЕ ---
            if (list.Count == 0) return "волк";
            // -------------------------------------------------------

            return list[new Random().Next(list.Count)].Name;
        }

        public static string GetCardByTribe(Tribe tribe)
        {
            var list = CardDefinitions.Values
                .Where(d =>
                    d.Tribe == tribe &&
                    DraftableCards.Any(draftName =>
                        draftName.Equals(d.Name, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (list.Count == 0) return "амальгама";

            return list[new Random().Next(list.Count)].Name;
        }

        // === БАЗА ДАННЫХ ВСЕХ КАРТ ===
        public static readonly Dictionary<string, CardDefinition> CardDefinitions =
            new Dictionary<string, CardDefinition>(StringComparer.OrdinalIgnoreCase)
            {
                // --- ТЕХНИЧЕСКИЕ ---
                ["1"] = new CardDefinition(CardType.Place_1, "1", 0, 0, 0, 0),
                ["2"] = new CardDefinition(CardType.Place_2, "2", 0, 0, 0, 0),
                ["3"] = new CardDefinition(CardType.Place_3, "3", 0, 0, 0, 0),
                ["4"] = new CardDefinition(CardType.Place_4, "4", 0, 0, 0, 0),
                ["стрелка"] = new CardDefinition(CardType.Arrow, "СТРЕЛКА", 0, 0, 0, 0),
                ["меч 1"] = new CardDefinition(CardType.Sword_1, "МЕЧ", 0, 0, 0, 0),
                ["меч 2"] = new CardDefinition(CardType.Sword_2, "МЕЧ", 0, 0, 0, 0),
                ["меч 1 вниз"] = new CardDefinition(CardType.Sword_1_Down, "МЕЧ", 0, 0, 0, 0),
                ["меч 2 вниз"] = new CardDefinition(CardType.Sword_2_Down, "МЕЧ", 0, 0, 0, 0),

                // --- ОБЪЕКТЫ ---
                ["плотина"] = new CardDefinition(CardType.Stump, "ПЛОТИНА", 0, 2, 0, 0,
                new List<Ability> { Ability.MadeOfStone }),
                ["пень"] = new CardDefinition(CardType.Stump, "ПЕНЬ", 0, 3, 0, 0,
                new List<Ability> { Ability.MadeOfStone }),
                ["булыжник"] = new CardDefinition(CardType.Boulder, "БУЛЫЖНИК", 0, 5, 0, 0,
                new List<Ability> { Ability.MightyLeap, Ability.MadeOfStone }),
                ["хвост"] = new CardDefinition(CardType.Tail, "ХВОСТ", 0, 2, 0, 0,
                new List<Ability> { Ability.MadeOfStone }),
                ["колокольчик"] = new CardDefinition(CardType.Chime, "КОЛОКОЛ", 0, 1, 0, 0,
                new List<Ability> { Ability.MadeOfStone, Ability.BeesWithin }),
                ["шкура"] = new CardDefinition(CardType.Useless, "ШКУРА", 0, 2, 0, 0),
                ["дым"] = new CardDefinition(CardType.Smoke, "ДЫМ", 0, 1, 0, 0,
                new List<Ability> { Ability.BoneKing }),
                ["золото"] = new CardDefinition(CardType.GoldNugget, "ЗОЛОТО", 0, 2, 0, 0,
                new List<Ability> { Ability.MightyLeap, Ability.MadeOfStone }),
                ["голод"] = new CardDefinition(CardType.Unknown, "ГОЛОД", 1, 1, 0, 0,
                new List<Ability> { Ability.Starvation, Ability.MightyLeap, Ability.MadeOfStone }),

                // --- МЕЛКИЕ ---
                ["кролик"] = new CardDefinition(CardType.Rabbit, "КРОЛИК", 0, 1, 0, 0),
                ["пчела"] = new CardDefinition(CardType.Bee, "ПЧЕЛА", 1, 1, 0, 0,
                new List<Ability> { Ability.Airborne }, Tribe.Insect),
                ["муравей"] = new CardDefinition(CardType.Ant, "МУРАВЕЙ", 1, 2, 0, 1,
                new List<Ability> { Ability.AntBased }, Tribe.Insect),
                ["белка"] = new CardDefinition(CardType.Squirrel, "БЕЛКА", 0, 1, 0, 0,
                null, Tribe.Squirrel),

                // --- ШКУРЫ ---
                ["шкура кролика"] = new CardDefinition(CardType.Pelt_Rabbit, "ШКУРА КРОЛИКА", 0, 1, 0, 0, null, Tribe.None),
                ["шкура волка"] = new CardDefinition(CardType.Pelt_Wolf, "ШКУРА ВОЛКА", 0, 2, 0, 0, null, Tribe.None),
                ["золотая шкура"] = new CardDefinition(CardType.Pelt_Golden, "ЗОЛОТАЯ ШКУРА", 0, 3, 0, 0, null, Tribe.None),

                // --- ГОВОРЯЩИЕ (УНИКАЛЬНЫЕ) ---
                ["горностай"] = new CardDefinition(CardType.Ermine, "ГОРНОСТАЙ", 1, 3, 0, 1),
                ["вонючка"] = new CardDefinition(CardType.Stinkbug, "ВОНЮЧКА", 1, 2, 2, 0,
                new List<Ability> { Ability.Stinky }, Tribe.Insect),
                ["малорослый волк"] = new CardDefinition(CardType.Wolf, "МАЛ. ВОЛК", 2, 2, 0, 1,
                null, Tribe.Canine),

                // --- ОБЫЧНЫЕ СУЩЕСТВА ---
                ["волк"] = new CardDefinition(CardType.Wolf, "ВОЛК", 3, 2, 0, 2, null, Tribe.Canine),
                ["кайот"] = new CardDefinition(CardType.cayote, "КАЙОТ", 2, 1, 4, 0, null, Tribe.Canine),
                ["опоссум"] = new CardDefinition(CardType.Opossum, "ОПОССУМ", 1, 1, 2, 0),
                ["волчонок"] = new CardDefinition(CardType.miniWolf, "ВОЛЧОНОК", 1, 1, 0, 1,
                new List<Ability> { Ability.Fledgling }, Tribe.Canine),
                ["замерзший опоссум"] = new CardDefinition(CardType.FrozenOpossum, "ЛЕД.ОПОССУМ", 0, 5, 1, 0,
                new List<Ability> { Ability.FrozenAway, Ability.MadeOfStone }),
                ["гадюка"] = new CardDefinition(CardType.Adder, "ГАДЮКА", 1, 1, 0, 2,
                new List<Ability> { Ability.Deathtouch }, Tribe.Reptile),
                ["богомол"] = new CardDefinition(CardType.Mantis, "БОГОМОЛ", 1, 1, 0, 1,
                new List<Ability> { Ability.BifurcatedStrike }, Tribe.Insect),
                ["вилорог"] = new CardDefinition(CardType.Pronghorn, "ВИЛОРОГ", 1, 3, 0, 2,
                new List<Ability> { Ability.Sprinter, Ability.BifurcatedStrike }, Tribe.Hooved),
                ["дикобраз"] = new CardDefinition(CardType.Porcupine, "ДИКОБРАЗ", 1, 2, 0, 1,
                new List<Ability> { Ability.SharpQuills }),
                ["крот"] = new CardDefinition(CardType.Mole, "КРОТ", 0, 4, 0, 1,
                new List<Ability> { Ability.Burrower, Ability.MightyLeap }),
                ["жаба"] = new CardDefinition(CardType.Bullfrog, "ЖАБА", 1, 2, 0, 1,
                new List<Ability> { Ability.MightyLeap }, Tribe.Reptile),
                ["черепаха"] = new CardDefinition(CardType.Turtle, "ЧЕРЕПАХА", 1, 6, 0, 2, null, Tribe.Reptile),
                ["зимородок"] = new CardDefinition(CardType.Kingfisher, "ЗИМОРОДОК", 1, 1, 0, 1,
                new List<Ability> { Ability.Waterborne, Ability.Airborne }, Tribe.Avian),
                ["акула"] = new CardDefinition(CardType.Shark, "АКУЛА", 3, 2, 0, 2, new List<Ability> { Ability.Waterborne }),
                ["ворон"] = new CardDefinition(CardType.Raven, "ВОРОН", 2, 3, 0, 2,
                new List<Ability> { Ability.Airborne }, Tribe.Avian),
                ["воробей"] = new CardDefinition(CardType.Sparrow, "ВОРОБЕЙ", 1, 2, 0, 1,
                new List<Ability> { Ability.Airborne }, Tribe.Avian),
                ["летучая мышь"] = new CardDefinition(CardType.Bat, "ЛЕТ.МЫШЬ", 2, 1, 4, 0,
                new List<Ability> { Ability.Airborne }),
                ["таракан"] = new CardDefinition(CardType.Cockroach, "ТАРАКАН", 1, 1, 4, 0,
                new List<Ability> { Ability.Unkillable }, Tribe.Insect),
                ["выдра"] = new CardDefinition(CardType.Unknown, "ВЫДРА", 1, 1, 0, 1, new List<Ability> { Ability.Waterborne }),
                ["кроточел"] = new CardDefinition(CardType.Mole, "КРОТОЧЕЛ", 0, 6, 0, 1,
                new List<Ability> { Ability.Burrower, Ability.MightyLeap }),

                // --- ОСОБЫЕ ФОРМЫ ---
                ["личинка"] = new CardDefinition(CardType.StrangeLarva, "ЛИЧИНКА", 0, 3, 0, 1,
                new List<Ability> { Ability.Fledgling }, Tribe.Insect, CardRarity.Rare),
                ["куколка"] = new CardDefinition(CardType.StrangeLarva, "КУКОЛКА", 0, 3, 0, 0,
                new List<Ability> { Ability.Fledgling }, Tribe.Insect, CardRarity.Rare),
                ["амеба"] = new CardDefinition(CardType.Amalgam, "АМЕБА", 1, 2, 2, 0,
                null, Tribe.None, CardRarity.Rare),

                ["черная коза"] = new CardDefinition(CardType.BlackGoat, "ЧЕРН.КОЗА", 0, 1, 0, 1,
                new List<Ability> { Ability.WorthySacrifice }, Tribe.Hooved),
                ["кошка"] = new CardDefinition(CardType.Cat, "КОШКА", 0, 1, 0, 1, new List<Ability> { Ability.ManyLives }),
                ["бобр"] = new CardDefinition(CardType.Beaver, "БОБР", 1, 1, 0, 1, new List<Ability> { Ability.DamBuilder }),
                ["кроличья нора"] = new CardDefinition(CardType.Warren, "НОРА", 0, 2, 0, 1, new List<Ability> { Ability.RabbitHole }),
                ["олень"] = new CardDefinition(CardType.Elk, "ОЛЕНЬ", 2, 4, 0, 2, new List<Ability> { Ability.Sprinter }, Tribe.Hooved),
                ["лось"] = new CardDefinition(CardType.MooseBuck, "ЛОСЬ", 3, 7, 0, 3, new List<Ability> { Ability.Hefty }, Tribe.Hooved),
                ["гончая"] = new CardDefinition(CardType.Bloodhound, "ГОНЧАЯ", 2, 3, 0, 2, new List<Ability> { Ability.Guardian }, Tribe.Canine),
                ["ищейка"] = new CardDefinition(CardType.Bloodhound, "ИЩЕЙКА", 2, 3, 0, 2, new List<Ability> { Ability.Guardian }, Tribe.Canine),
                ["сорока"] = new CardDefinition(CardType.Magpie, "СОРОКА", 1, 1, 0, 2, new List<Ability> { Ability.Airborne, Ability.Hoarder }, Tribe.Avian),
                ["мыши"] = new CardDefinition(CardType.FieldMice, "МЫШИ", 2, 2, 0, 2, new List<Ability> { Ability.Fecundity }),
                ["крысиный король"] = new CardDefinition(CardType.RatKing, "КРЫС.КОРОЛЬ", 2, 1, 0, 2, new List<Ability> { Ability.BoneKing }),
                ["гризли"] = new CardDefinition(CardType.Grizzly, "ГРИЗЛИ", 4, 6, 0, 3),
                ["мул"] = new CardDefinition(CardType.Mule, "МУЛ", 0, 5, 0, 0, new List<Ability> { Ability.Sprinter }),
                ["сцинк"] = new CardDefinition(CardType.Reptile, "СЦИНК", 1, 2, 0, 1, new List<Ability> { Ability.LooseTail }, Tribe.Reptile),
                ["муравьиная матка"] = new CardDefinition(CardType.Ant, "МАТКА", 2, 3, 0, 2, new List<Ability> { Ability.AntSpawner }, Tribe.Insect),
                ["вожак"] = new CardDefinition(CardType.Wolf, "ВОЖАК", 1, 2, 0, 1, new List<Ability> { Ability.Leader }, Tribe.Canine),
                ["ведро с приманкой"] = new CardDefinition(CardType.BaitBucket, "ПРИМАНКА", 0, 1, 0, 0),
                ["крыса"] = new CardDefinition(CardType.PackRat, "КРЫСА", 2, 2, 0, 2, new List<Ability> { Ability.PackRat }),

                // --- РЕДКИЕ И СПЕЦИАЛЬНЫЕ ---
                ["геккон"] = new CardDefinition(CardType.Geck, "ГЕККОН", 1, 1, 0, 0, null, Tribe.Reptile, CardRarity.Rare),
                ["богомол бог"] = new CardDefinition(CardType.MantisGod, "БОГ-БОГОМОЛ", 1, 1, 0, 1,
                new List<Ability> { Ability.TrifurcatedStrike }, Tribe.Insect, CardRarity.Rare),
                ["человек мотылек"] = new CardDefinition(CardType.Mothman, "МОТЫЛЕК", 7, 3, 0, 0,
                new List<Ability> { Ability.Airborne }, Tribe.Insect, CardRarity.Rare),
                ["уроборос"] = new CardDefinition(CardType.Ouroboros, "УРОБОРОС", 1, 1, 0, 2,
                new List<Ability> { Ability.Unkillable }, Tribe.Reptile, CardRarity.Rare),
                ["амальгама"] = new CardDefinition(CardType.Amalgam, "АМАЛЬГАМА", 3, 3, 0, 2, null, Tribe.None, CardRarity.Rare),
                ["ураюли"] = new CardDefinition(CardType.Urayuli, "УРАЮЛИ", 7, 7, 0, 4, null, Tribe.None, CardRarity.Rare),
                ["длинный олень"] = new CardDefinition(CardType.Elk, "ДЛИН.ОЛЕНЬ", 2, 4, 4, 0,
                new List<Ability> { Ability.Sprinter, Ability.DoubleStrike }, Tribe.Hooved, CardRarity.Rare),
                ["звонарь"] = new CardDefinition(CardType.Unknown, "ЗВОНАРЬ", 2, 2, 0, 2, new List<Ability> { Ability.Bellist }, Tribe.None, CardRarity.Rare),
                ["странная лягушка"] = new CardDefinition(CardType.StrangeFrog, "СТР.ЛЯГУШКА", 1, 2, 0, 1,
                new List<Ability> { Ability.MightyLeap }, Tribe.Reptile),
                ["прыгающая ловушка"] = new CardDefinition(CardType.LeapingTrap, "ЛОВУШКА", 0, 1, 0, 0,
                new List<Ability> { Ability.SteelTrap, Ability.MightyLeap }),

                // --- КАРТЫ ДЛЯ ГАЛЕРЕИ ---
                ["уродец"] = new CardDefinition(CardType.Unknown, "УРОДЕЦ", 1, 3, 2, 0, null, Tribe.None, CardRarity.Rare),
                ["дитя 13"] = new CardDefinition(CardType.Unknown, "ДИТЯ 13", 0, 1, 0, 1,
                new List<Ability> { Ability.ManyLives, Ability.Fledgling }, Tribe.Hooved, CardRarity.Rare),
                ["рука"] = new CardDefinition(CardType.Unknown, "РУКА", 0, 1, 0, 0, null, Tribe.None, CardRarity.Rare),
                ["зеркало"] = new CardDefinition(CardType.Unknown, "ЗЕРКАЛО", 0, 1, 0, 0, null, Tribe.None, CardRarity.Rare),
                ["луна"] = new CardDefinition(CardType.TheMoon, "ЛУНА", 1, 40, 0, 0,
                new List<Ability> { Ability.MoonStrike, Ability.MightyLeap }, Tribe.None, CardRarity.Rare),
            };

        public static Card CreateCard(string cardName)
        {
            if (string.IsNullOrWhiteSpace(cardName)) return Card.CreateEmpty();

            // 1. Сначала ищем в базе обычных карт
            if (CardDefinitions.TryGetValue(cardName, out CardDefinition def))
            {
                return CreateCardFromDef(def);
            }

            // 2. Если не нашли, ищем в сохраненных картах смерти
            var deathCard = SaveSystem.PlayerDeathCards.FirstOrDefault(d =>
                d.Name.Equals(cardName, StringComparison.OrdinalIgnoreCase));
            if (deathCard != null)
            {
                return CreateCardFromDef(deathCard);
            }

            // 3. Поиск мутировавших (имя+)
            var defPair = CardDefinitions.FirstOrDefault(x => cardName.ToUpper().StartsWith(x.Key.ToUpper()));
            if (defPair.Key != null)
            {
                var bestMatch = CardDefinitions
                    .Where(x => cardName.ToUpper().StartsWith(x.Key.ToUpper()))
                    .OrderByDescending(x => x.Key.Length)
                    .FirstOrDefault();
                if (bestMatch.Key != null) return CreateCardFromDef(bestMatch.Value);
            }

            return Card.CreateEmpty();
        }

        private static Card CreateCardFromDef(CardDefinition def)
        {
            Card newCard = new Card(def.Type, def.Name, def.Attack, def.Health, def.Cost, def.BloodCost,
                new List<Ability>(def.Abilities), def.Tribe, def.Rarity);

            if (newCard.Name.ToUpper() == "УРОБОРОС")
            {
                newCard.Attack = Game.OuroborosAttack;
                newCard.Health = Game.OuroborosHealth;
                newCard.DisplayAttack = newCard.Attack;
            }

            return newCard;
        }

        // === ИЗМЕНЕНО: ГОРНОСТАЙ И ВОНЮЧКА УДАЛЕНЫ ИЗ ОБЫЧНОГО СПИСКА ===
        public static List<string> DraftableCards => CommonCards.Concat(RareCards).ToList();

        public static List<string> CommonCards => new List<string>
        {
            "волк", "кайот", "опоссум", "гадюка",
            "богомол", "вилорог", "дикобраз", "крот", "жаба",
            "черепаха", "зимородок", "акула", "ворон", "воробей",
            "летучая мышь", "таракан", "черная коза", "кошка", "муравей",
            "бобр", "кроличья нора", "олень", "лось", "гончая",
            "сорока", "мыши", "крысиный король", "гризли", "сцинк",
            "муравьиная матка", "вожак", "кроточел", "выдра", "волчонок"
        };

        public static List<string> RareCards => new List<string>
        {
            "геккон", "богомол бог", "человек мотылек", "уроборос",
            "амальгама", "ураюли", "звонарь", "длинный олень",
            "личинка", "дитя 13", "уродец"
        };
    }

    // Классы Card, AbilityInfo, CardDefinition и enum остаются без изменений
    public class Card
    {
        public CardType Type { get; set; }
        public string Name { get; set; }
        public int Attack { get; set; }
        public int DisplayAttack { get; set; }
        public int Health { get; set; }
        public int Cost { get; set; }
        public int BloodCost { get; set; }
        public List<Ability> Abilities { get; set; } = new List<Ability>();
        public Tribe Tribe { get; set; }
        public CardRarity Rarity { get; set; }
        public bool IsEmpty => Type == CardType.Empty;

        public Card(CardType type, string name, int attack, int health, int cost, int bloodCost,
            List<Ability> abilities, Tribe tribe = Tribe.None, CardRarity rarity = CardRarity.Common)
        {
            Type = type;
            Name = name;
            Attack = attack;
            DisplayAttack = attack;
            Health = health;
            Cost = cost;
            BloodCost = bloodCost;
            Abilities = abilities ?? new List<Ability>();
            Tribe = tribe;
            Rarity = rarity;
        }

        public bool HasAbility(Ability ability) => Abilities != null && Abilities.Contains(ability);
        public static Card CreateEmpty() => new Card(CardType.Empty, "", 0, 0, 0, 0, null);
        public static Card CreateFromName(string name) => CardConfig.CreateCard(name);
    }

    public enum CardType
    {
        Place_1, Place_2, Place_3, Place_4, Arrow, Empty,
        Squirrel, Smoke, Ermine, Wolf, cayote, Adder, Amalgam, Ant, Bee, Beaver, BlackGoat, Bloodhound,
        Bullfrog, Cat, Cockroach, Elk, FieldMice, Geck, Grizzly, Kingfisher, Magpie,
        Mantis, MantisGod, Mole, MooseBuck, Mothman, Opossum, Ouroboros, Porcupine,
        Pronghorn, RatKing, Raven, Shark, Sparrow, Stinkbug, Stump, Urayuli, Warren,
        Turtle, Rabbit, miniWolf, Bat, Boulder, Mule, GoldNugget, BaitBucket,
        Tail, Chime, StrangeLarva, FrozenOpossum, Reptile,
        Sword_1, Sword_2, Sword_1_Down, Sword_2_Down, Unknown, Useless,
        Pelt_Rabbit, Pelt_Wolf, Pelt_Golden,
        Choice_Cost_1, Choice_Cost_2, Choice_Cost_3, Choice_Cost_Bone,
        Choice_Tribe_Canine, Choice_Tribe_Avian, Choice_Tribe_Insect, Choice_Tribe_Reptile, Choice_Tribe_Hooved, StrangeFrog, LeapingTrap,
        DeathCard, TheMoon, PackRat
    }

    public enum Ability
    {
        None, Airborne, Deathtouch, Stinky, BifurcatedStrike, TrifurcatedStrike, DoubleStrike,
        SharpQuills, Waterborne, MightyLeap, AntBased, DamBuilder, RabbitHole, Hoarder, BoneKing,
        WorthySacrifice, ManyLives, Fecundity, BeesWithin, AntSpawner, Bellist, Leader, Sprinter,
        Hefty, Burrower, Guardian, Unkillable, CorpseEater, SteelTrap, LooseTail, MadeOfStone,
        FrozenAway, MoonStrike, TouchOfDeath, Fledgling, PackRat, Starvation
    }

    public enum Tribe { None, Canine, Insect, Avian, Reptile, Hooved, Squirrel }
    public enum CardRarity { Common, Rare }

    public static class AbilityInfo
    {
        public static readonly Dictionary<Ability, string> Icons = new Dictionary<Ability, string>
        {
            { Ability.Airborne, "☁" },
            { Ability.Waterborne, "~~" },
            { Ability.MightyLeap, @"/\" },
            { Ability.Burrower, @"\/" },
            { Ability.Sprinter, ">>" },
            { Ability.Hefty, "[]" },
            { Ability.BifurcatedStrike, "<>" },
            { Ability.TrifurcatedStrike, "Ψ" },
            { Ability.DoubleStrike, "x2" },
            { Ability.Deathtouch, "☠" },
            { Ability.TouchOfDeath, "☠" },
            { Ability.SharpQuills, "}{" },
            { Ability.Stinky, "~" },
            { Ability.Leader, "*" },
            { Ability.Guardian, "!!" },
            { Ability.MadeOfStone, "##" },
            { Ability.Unkillable, "∞" },
            { Ability.Fledgling, "^" },
            { Ability.WorthySacrifice, "+3" },
            { Ability.BoneKing, "+Y" },
            { Ability.ManyLives, "9L" },
            { Ability.RabbitHole, "()" },
            { Ability.DamBuilder, "||" },
            { Ability.Bellist, "Ω" },
            { Ability.BeesWithin, "bb" },
            { Ability.AntSpawner, "8>" },
            { Ability.AntBased, "}8{" },
            { Ability.Fecundity, "++" },
            { Ability.Hoarder, "?" },
            { Ability.CorpseEater, "XC" },
            { Ability.SteelTrap, "><" },
            { Ability.LooseTail, "~'" },
            { Ability.FrozenAway, "**" },
            { Ability.MoonStrike, "☾" }
        };

        public static string GetIcon(Ability ability) => Icons.ContainsKey(ability) ? Icons[ability] : "?";
    }

    public class CardDefinition
    {
        public CardType Type { get; }
        public string Name { get; }
        public int Attack { get; }
        public int Health { get; }
        public int Cost { get; }
        public int BloodCost { get; }
        public List<Ability> Abilities { get; }
        public Tribe Tribe { get; }
        public CardRarity Rarity { get; }

        public CardDefinition(CardType type, string name, int attack, int health, int cost, int bloodCost,
            List<Ability> abilities = null, Tribe tribe = Tribe.None, CardRarity rarity = CardRarity.Common)
        {
            Type = type;
            Name = name;
            Attack = attack;
            Health = health;
            Cost = cost;
            BloodCost = bloodCost;
            Abilities = abilities ?? new List<Ability>();
            Tribe = tribe;
            Rarity = rarity;
        }
    }
}