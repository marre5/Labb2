using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER.Enemies
{
    internal class Rat : Enemy
    {
        public Rat()
        {
            Name = "Rat";
            HP = 10;
            CharSymbol = 'r';
            ColorChoice = ConsoleColor.Red;
            AttackDice = new Dice(1, 6, 3);
            DefenceDice = new Dice(1, 6, 1);
        }
        public override void Update(LevelData levelData, Combat combat)
        {
            if (IsDead) return;

            int oldX = X;
            int oldY = Y;
            int newX = X;
            int newY = Y;

            int direction = rnd.Next(4);
            switch (direction)
            {
                case 0: newX++; break;
                case 1: newX--; break;
                case 2: newY++; break;
                case 3: newY--; break;
            }

            if (levelData.Player.X == newX && levelData.Player.Y == newY)
            {
                combat.EnemyAttacksPlayer(this, levelData.Player, levelData);
                return;
            }

            bool blocked = false;
            foreach (var element in levelData.Elements)
            {
                if ((element is Wall || element is Enemy) && element.X == newX && element.Y == newY)
                {
                    blocked = true;
                }
            }

            if (!blocked)
            {
                X = newX;
                Y = newY;
                Console.SetCursorPosition(oldX, oldY + 2);
                Console.Write(' ');
            }
        }

    }
}
    

