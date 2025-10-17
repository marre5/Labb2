using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER
{
    internal class Player : LevelElement
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public Dice AttackDice { get; set; }
        public Dice DefenceDice { get; set; }
        public Player()
        {
            Name = "Player";
            HP = 100;
            CharSymbol = '@';
            ColorChoice = ConsoleColor.Yellow;
            AttackDice = new Dice(2, 6, 2);
            DefenceDice = new Dice(2, 6, 0);
        }
         public void Update()
        {
            var key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.W:
                    Y--;
                    break;
                case ConsoleKey.S:
                    Y++;
                    break;
                case ConsoleKey.A:
                    X--;
                    break;
                case ConsoleKey.D:
                    X++;
                    break;
            }
        }
    }
}
