using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace alpha_073_011626
{
    public static class MycologistScreen
    {
        public static void Run()
        {
            Dialog_system.CurrentFace = FaceType.Mycologist;
            Graphics.ClearArea(0, 0, Graphics.Width, Graphics.Height);
            Dialog_system.DrawFace(FaceType.Mycologist);
            Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);
            Dialog_system.DialogueSystem.PrintDialogue("Мы доктора... Мы лечим...");
            Thread.Sleep(500);

            var duplicates = Game.RunDeck
                .GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicates.Count == 0)
            {
                Dialog_system.DialogueSystem.PrintDialogue("У тебя нет пары... Но мы можем помочь.");
                Thread.Sleep(500);
                Dialog_system.DialogueSystem.PrintDialogue("Возьми это... Скоро пригодится.");

                if (Game.RunDeck.Count > 0)
                {
                    string randomCard = Game.RunDeck[new Random().Next(Game.RunDeck.Count)];
                    Game.RunDeck.Add(randomCard);
                    Graphics.ResetBuffer();
                    Dialog_system.DrawFace(FaceType.Mycologist);
                    Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);
                    Layout.WriteAt(Layout.BoardX, 18, "ПОЛУЧЕНА КОПИЯ:", ConsoleColor.Green);
                    CardRenderer.RenderCardRow(new Card[] { Card.CreateFromName(randomCard) }, 22, 0, null, Layout.BoardX);
                    Graphics.Display();
                    Thread.Sleep(2000);
                }
                else
                {
                    Dialog_system.DialogueSystem.PrintDialogue("У тебя даже колоды нет... Уходи.");
                }
                Dialog_system.CurrentFace = FaceType.Leshy;
                return;
            }

            Dialog_system.DialogueSystem.PrintDialogue("Нам нужен образец... Два одинаковых...");
            string selectedName = SelectDuplicateVisual(duplicates);

            if (!string.IsNullOrEmpty(selectedName))
            {
                PerformSurgery(selectedName);
            }
            Dialog_system.CurrentFace = FaceType.Leshy;
        }

        private static string SelectDuplicateVisual(List<string> duplicates)
        {
            int selection = 0;
            while (true)
            {
                Graphics.ResetBuffer();
                Dialog_system.DrawFace(FaceType.Mycologist);
                Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);
                Layout.WriteAt(Layout.BoardX, 13, "ВЫБЕРИТЕ ПАРУ ДЛЯ ОПЕРАЦИИ:", ConsoleColor.Cyan);

                int startY = 17;
                string currentName = duplicates[selection];
                Card c1 = Card.CreateFromName(currentName);
                Card c2 = Card.CreateFromName(currentName);
                int centerX = Layout.BoardX + 6;

                CardRenderer.RenderCardRow(new Card[] { c1, c2 }, startY, 0, null, centerX);
                Layout.WriteAt(Layout.BoardX, 35, $"< {selection + 1} / {duplicates.Count} >", ConsoleColor.Gray);
                Layout.WriteAt(Layout.BoardX, 37, "[СТРЕЛКИ] Выбор пары | [ENTER] Сшить", ConsoleColor.Green);

                Graphics.Display();
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow) { selection--; if (selection < 0) selection = duplicates.Count - 1; }
                else if (key == ConsoleKey.RightArrow) { selection++; if (selection >= duplicates.Count) selection = 0; }
                else if (key == ConsoleKey.Enter) return duplicates[selection];
            }
        }

        private static void PerformSurgery(string cardName)
        {
            CardDefinition def = null;
            if (CardConfig.CardDefinitions.ContainsKey(cardName))
            {
                def = CardConfig.CardDefinitions[cardName];
            }
            else
            {
                Card temp = CardConfig.CreateCard(cardName);
                def = new CardDefinition(temp.Type, temp.Name, temp.Attack, temp.Health, temp.Cost, temp.BloodCost, temp.Abilities, temp.Tribe, temp.Rarity);
            }

            for (int i = 0; i < 2; i++)
            {
                string toRemove = Game.RunDeck.FirstOrDefault(s => s.Equals(cardName, StringComparison.OrdinalIgnoreCase));
                if (toRemove != null) Game.RunDeck.Remove(toRemove);
            }

            string newName = def.Name + " (ЭКСП)";
            int newAtk = def.Attack * 2;
            int newHp = def.Health * 2;

            if (!CardConfig.CardDefinitions.ContainsKey(newName))
            {
                CardConfig.CardDefinitions[newName] = new CardDefinition(
                    def.Type, newName, newAtk, newHp,
                    def.Cost, def.BloodCost,
                    new List<Ability>(def.Abilities), def.Tribe, def.Rarity
                );
            }

            Game.RunDeck.Add(newName);

            Graphics.ResetBuffer();
            Dialog_system.DrawFace(FaceType.Mycologist);
            Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);
            for (int i = 0; i < 3; i++)
            {
                Layout.WriteAt(Layout.BoardX + 5, 20, "*ЗВУКИ ПИЛЫ И НИТОК*", ConsoleColor.Red);
                Graphics.Display();
                Thread.Sleep(300);
                Layout.WriteAt(Layout.BoardX + 5, 20, "                     ");
                Graphics.Display();
                Thread.Sleep(200);
            }

            Graphics.ResetBuffer();
            Dialog_system.DrawFace(FaceType.Mycologist);
            Graphics.ClearArea(0, 12, Graphics.Width, Graphics.Height - 12);

            Card result = Card.CreateFromName(newName);
            CardRenderer.RenderCardRow(new Card[] { result }, 18, 0, null, Layout.BoardX);
            Graphics.Display();

            Dialog_system.DialogueSystem.PrintDialogue("Срослось... Теперь это единое целое.");
        }
    }
}