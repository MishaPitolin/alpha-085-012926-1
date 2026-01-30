using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace alpha_073_011626
{
    public static class SaveSystem
    {
        private const string SAVE_FILE = "save_data.txt";

        public static int RunCount = 0;
        public static List<CardDefinition> PlayerDeathCards = new List<CardDefinition>();

        public static void Save()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(SAVE_FILE))
                {
                    sw.WriteLine(RunCount);

                    sw.WriteLine(PlayerDeathCards.Count);
                    foreach (var card in PlayerDeathCards)
                    {
                        sw.WriteLine(SerializeCard(card));
                    }

                    sw.WriteLine(Game.RunDeck.Count);
                    foreach (string cardName in Game.RunDeck)
                    {
                        if (CardConfig.CardDefinitions.TryGetValue(cardName, out CardDefinition def))
                        {
                            sw.WriteLine(SerializeCard(def));
                        }
                        else
                        {
                            Card temp = Card.CreateFromName(cardName);
                            CardDefinition tempDef = new CardDefinition(
                                temp.Type, temp.Name, temp.Attack, temp.Health,
                                temp.Cost, temp.BloodCost, temp.Abilities, temp.Tribe, temp.Rarity
                            );
                            sw.WriteLine(SerializeCard(tempDef));
                        }
                    }
                }
            }
            catch { }
        }

        public static void Load()
        {
            RunCount = 0;
            PlayerDeathCards.Clear();

            if (!File.Exists(SAVE_FILE)) return;

            try
            {
                using (StreamReader sr = new StreamReader(SAVE_FILE))
                {
                    string runLine = sr.ReadLine();
                    if (int.TryParse(runLine, out int r)) RunCount = r;

                    string deathCountLine = sr.ReadLine();
                    if (int.TryParse(deathCountLine, out int deathCount))
                    {
                        for (int i = 0; i < deathCount; i++)
                        {
                            string line = sr.ReadLine();
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                CardDefinition def = ParseCardString(line, CardType.DeathCard);
                                if (def != null)
                                {
                                    PlayerDeathCards.Add(def);
                                    if (!CardConfig.CardDefinitions.ContainsKey(def.Name))
                                    {
                                        CardConfig.CardDefinitions[def.Name] = def;
                                    }
                                }
                            }
                        }
                    }

                    string deckCountLine = sr.ReadLine();
                    if (deckCountLine != null && int.TryParse(deckCountLine, out int deckCount))
                    {
                        for (int i = 0; i < deckCount; i++)
                        {
                            string line = sr.ReadLine();
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                CardDefinition def = ParseCardString(line, CardType.Unknown);
                                if (def != null)
                                {
                                    if (!CardConfig.CardDefinitions.ContainsKey(def.Name))
                                    {
                                        CardConfig.CardDefinitions[def.Name] = def;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private static string SerializeCard(CardDefinition card)
        {
            string sigils = string.Join(",", card.Abilities.Select(a => (int)a));
            return $"{card.Name}|{card.Attack}|{card.Health}|{card.Cost}|{card.BloodCost}|{sigils}|{(int)card.Type}|{(int)card.Tribe}|{(int)card.Rarity}";
        }

        private static CardDefinition ParseCardString(string line, CardType forceType)
        {
            try
            {
                var parts = line.Split('|');
                if (parts.Length < 6) return null;

                string name = parts[0];
                int atk = int.Parse(parts[1]);
                int hp = int.Parse(parts[2]);
                int cost = int.Parse(parts[3]);
                int blood = int.Parse(parts[4]);

                List<Ability> abilities = new List<Ability>();
                string sigilsRaw = parts[5];

                if (!string.IsNullOrEmpty(sigilsRaw))
                {
                    var sIds = sigilsRaw.Split(',');
                    foreach (var idStr in sIds)
                    {
                        if (int.TryParse(idStr, out int id))
                        {
                            abilities.Add((Ability)id);
                        }
                    }
                }

                CardType type = forceType;
                Tribe tribe = Tribe.None;
                CardRarity rarity = CardRarity.Common;

                if (parts.Length >= 9)
                {
                    if (forceType == CardType.Unknown) type = (CardType)int.Parse(parts[6]);
                    tribe = (Tribe)int.Parse(parts[7]);
                    rarity = (CardRarity)int.Parse(parts[8]);
                }
                else
                {
                    if (type == CardType.Unknown) type = CardType.Useless;
                }

                return new CardDefinition(type, name, atk, hp, cost, blood, abilities, tribe, rarity);
            }
            catch
            {
                return null;
            }
        }
    }
}