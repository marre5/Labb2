using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER
{
    internal class Dice
    {
        private static Random rnd = new Random();
        public int NumberOfDice { get; set; }
        public int SidesPerDice { get; set; }
        public int Modifier { get; set; }

        public Dice(int numberOfdice, int sidesPerDice, int modifier)
        {
            NumberOfDice = numberOfdice;
            SidesPerDice = sidesPerDice;
            Modifier = modifier;
        }
        public int Roll()
        {
            int total = 0;
            for (int i = 0; i < NumberOfDice; i++)
            {
                total += rnd.Next(1, SidesPerDice + 1);
            }
            total += Modifier;
            return total;
        }
    }
}
