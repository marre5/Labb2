using DUNGEONCRAWLER.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER
{
    internal class Combat : Program
    {
        private static void BattleText(int row, string message)
        {
            Console.SetCursorPosition(0, row);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, row);
            Console.Write(message);
        }
        private void ClearBattleText()
        {
            for (int row = 24; row <= 28; row++)
            {
                Console.SetCursorPosition(0, row);
                Console.Write(new string(' ', Console.WindowWidth));
            }
        }

        public void PlayerAttacksEnemy(Player player, Enemy enemy, LevelData levelData, int turnCount)
        {
            if (enemy.IsDead) return;

            int playerAttack = player.AttackDice.Roll();
            int enemyDefence = enemy.DefenceDice.Roll();

            if (playerAttack > enemyDefence)
            {
                enemy.HP -= playerAttack - enemyDefence;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            BattleText(24, $"{player.Name} engages {enemy.Name}.");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            BattleText(25, $"You deal {Math.Max(0, playerAttack - enemyDefence)} damage, leaving {enemy.Name} with {enemy.HP}HP left.");
            Console.ResetColor();

            if (enemy.HP <= 0)
            {
                enemy.IsDead = true;
                levelData.Elements.Remove(enemy);
                Console.SetCursorPosition(enemy.X, enemy.Y + 2);
                Console.Write(' ');

                Console.ForegroundColor = ConsoleColor.Green;
                BattleText(26, $"{enemy.Name} dies, you have succesfully killed it!");
                Console.ResetColor();

                return;
            }

            int enemyAttack = enemy.AttackDice.Roll();
            int playerDefence = player.DefenceDice.Roll();

            if (enemyAttack > playerDefence)
            {
                player.HP -= enemyAttack - playerDefence;
            }

            BattleText(26, $"{enemy.Name} attacks back and deals {Math.Max(0, enemyAttack - playerDefence)} damage, leaving you with {player.HP}HP left.");

            if (player.HP <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                BattleText(21, $"You reached turn {turnCount - 1}.");
                Console.ResetColor();
                Console.WriteLine();
                Console.BackgroundColor = ConsoleColor.Red;
                string message = ">>>>>>YOU HAVE BEEN DEFEATED! GAME OVER!<<<<<<";
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.Write(message);
                Console.ResetColor();

                throw new PlayerDead();
            }
        }
        public void EnemyAttacksPlayer(Enemy enemy, Player player, LevelData levelData)
        {
          if (enemy.IsDead)
            {
                return;
            }

            int enemyAttack = enemy.AttackDice.Roll();
            int playerDefence = player.DefenceDice.Roll();

            if (enemyAttack > playerDefence)
            {
                player.HP -= enemyAttack - playerDefence;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            BattleText(24, $"{enemy.Name} engages you!");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            BattleText(25, $"{enemy.Name} deals {Math.Max(0, enemyAttack - playerDefence)} damage, leaving you with {player.HP}HP left.");
            Console.ResetColor();



            if (player.HP <= 0)
            {
                Console.BackgroundColor = ConsoleColor.Red;

                Console.SetCursorPosition(0, 23);
                string message = ">>>>>>YOU HAVE BEEN DEFEATED! GAME OVER!<<<<<<";
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.Write(message);
                Console.ResetColor();

                throw new PlayerDead();
            }

            if (player.HP > 0)
            {
            int playerAttack = player.AttackDice.Roll();
            int enemyDefence = enemy.DefenceDice.Roll();

            if (playerAttack > enemyDefence)
            {
                enemy.HP -= playerAttack - enemyDefence;
            }


            Console.ForegroundColor = ConsoleColor.Green;
            BattleText(26, $"You attack back and deal {Math.Max(0, playerAttack - enemyDefence)} damage, leaving {enemy.Name} with {enemy.HP}HP left.");
            Console.ResetColor();
            }

            if (enemy.HP <= 0)
            {
                Console.SetCursorPosition(enemy.X, enemy.Y + 2);
                Console.Write(' ');

                enemy.IsDead = true;
                levelData.Elements.Remove(enemy);

                Console.ForegroundColor = ConsoleColor.Green;
                BattleText(26, $"{enemy.Name} dies, you have succesfully killed it AND with a counter-attack too! Efficient!");
                Console.ResetColor();

                return;
            }
        }
    }
}
