using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER.Enemies
{
    internal abstract class Enemy : LevelElement
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public Dice AttackDice { get; set; }
        public Dice DefenceDice { get; set; }

        public bool IsDead { get; set; }

        public abstract void Update(LevelData levelData, Combat combat);

        protected static Random rnd = new Random();

    }
}
