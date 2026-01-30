using System.Collections.Generic;

namespace alpha_073_011626
{
    public static class Decks
    {
        public static void SetupTutorialState()
        {
            // 1. Очистка
            Game.PlayerArm.Cards.Clear();
            BattleSystem.CurrentDeck = new Game.Deck(new List<string>());

            // 2. Глобальная колода (ВСЕГДА 4 КАРТЫ)
            // Это то, что у игрока есть "вообще".
            Game.RunDeck = new List<string>
            {
                "горностай",
                "черепаха",
                "волк",
                "волк"
            };

            // 3. Рука для обучения (Скрипт требует эти карты)
            // Мы "вынимаем" их из колоды и кладем в руку.
            Game.PlayerArm.Draw("белка");     // +1 (Расходник)
            Game.PlayerArm.Draw("горностай"); // 1-я карта
            Game.PlayerArm.Draw("волк");      // 2-я карта
            Game.PlayerArm.Draw("волк");      // 3-я карта

            // 4. КОЛОДА ДЛЯ БОЯ (То, что осталось)
            // Было 4 карты (Горностай, Черепаха, Волк, Волк).
            // Мы забрали 3 (Горностай, Волк, Волк).
            // Значит, в стопке осталась только ЧЕРЕПАХА.
            BattleSystem.CurrentDeck = new Game.Deck(new List<string> { "черепаха" });
        }
    }
}