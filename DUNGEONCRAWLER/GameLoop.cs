using DUNGEONCRAWLER;
using DUNGEONCRAWLER.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DUNGEONCRAWLER
{
    internal class GameLoop
    {
        private LevelData levelData;
        private int turnCount = 0;
        private Combat combat;

        public GameLoop(LevelData levelData)
        {
            this.levelData = levelData;
            this.levelData.GameLoop = this;
            combat = new Combat();
        }

        public void Run()
        {
            Console.CursorVisible = false;


            while (true)
            {
                Console.SetCursorPosition(0, 0);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(new string(' ', Console.WindowWidth));
                Console.SetCursorPosition(0, 0);
                Console.Write($"Name: {levelData.Player.Name} | HP: {levelData.Player.HP}/100 | Turns: {turnCount}");
                Console.ResetColor();

                int rangeOfVision = 5;

                foreach (var element in levelData.Elements)
                {
                    double distance = Math.Sqrt(Math.Pow(element.X - levelData.Player.X, 2) + Math.Pow(element.Y - levelData.Player.Y, 2));

                    if (distance <= rangeOfVision)
                    {
                        element.discoveredArea = true;
                    }
                }

                foreach (var element in levelData.Elements)
                {
                    if (!(element is Enemy) && element.discoveredArea)
                    {
                        element.Draw();
                    }
                }

                var key = Console.ReadKey(true);

                int newX = levelData.Player.X;
                int newY = levelData.Player.Y;


                switch (key.Key)
                {
                    case ConsoleKey.W: newY--; break;
                    case ConsoleKey.A: newX--; break;
                    case ConsoleKey.S: newY++; break;
                    case ConsoleKey.D: newX++; break;
                }

                turnCount++;

                for (int row = 24; row <= 28; row++)
                {
                    Console.SetCursorPosition(0, row);
                    Console.Write(new string(' ', Console.WindowWidth));
                }

                bool blocked = levelData.Elements.Any(element => element is Wall && element.X == newX && element.Y == newY);

                Enemy enemyNearby = levelData.Elements.OfType<Enemy>().FirstOrDefault(element => element.X == newX && element.Y == newY);

                if (enemyNearby != null)
                {
                    combat.PlayerAttacksEnemy(levelData.Player, enemyNearby, levelData, turnCount);
                }
                else if (!blocked)
                {
                    int oldX = levelData.Player.X;
                    int oldY = levelData.Player.Y;
                    levelData.Player.X = newX;
                    levelData.Player.Y = newY;
                    Console.SetCursorPosition(oldX, oldY + 2);
                    Console.Write(' ');
                }

                var deadEnemies = levelData.Elements.OfType<Enemy>().Where(element => element.IsDead).ToList();
                foreach (var dead in deadEnemies)
                {
                    Console.SetCursorPosition(dead.X, dead.Y + 2);
                    Console.Write(' ');
                    levelData.Elements.Remove(dead);
                }

                levelData.Player.Draw();

                foreach (var enemy in levelData.Elements.OfType<Enemy>().ToList())
                {
                    if (enemy.IsDead) continue;

                    int oldX = enemy.X;
                    int oldY = enemy.Y;

                    enemy.Update(levelData, combat);

                    Console.SetCursorPosition(oldX, oldY + 2);
                    Console.Write(' ');

                    if (enemy.IsDead)
                    {
                    levelData.Elements.Remove(enemy);

                    continue;
                    }


                    double enemyDistance = Math.Sqrt(Math.Pow(enemy.X - levelData.Player.X, 2) + Math.Pow(enemy.Y - levelData.Player.Y, 2));
                    if (enemyDistance <= rangeOfVision)
                    {
                        enemy.Draw();
                    }
                }
            } 
        }
    }
}

