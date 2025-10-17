using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER.Enemies
{
    internal class Snake : Enemy
    {
        public Snake()
        {
        Name = "Snake";
        HP = 25;
        CharSymbol = 's';
        ColorChoice = ConsoleColor.Green;
        AttackDice = new Dice(3, 4, 2);
        DefenceDice = new Dice(1, 8, 5);

        }
        public override void Update(LevelData levelData, Combat combat)
        {
            int newX = X;
            int newY = Y;

            int dx = X - levelData.Player.X;
            int dy = Y - levelData.Player.Y;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance > 2)
            {
                return;
            }
            
            if (X > levelData.Player.X) { newX++; }
            else if (X < levelData.Player.X) { newX--; }
            else if (Y > levelData.Player.Y) { newY++; }
            else if (Y < levelData.Player.Y) { newY--; }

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
            }
        }
    }
}
