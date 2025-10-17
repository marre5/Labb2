using DUNGEONCRAWLER.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER
{
    internal class LevelData
    {
        private List<LevelElement> elements = new List<LevelElement>();

        public List<LevelElement> Elements => elements;

        public Player Player { get; private set; }
        public GameLoop GameLoop { get; set; }

        public void Load(string Level1)
        {
            string[] lines = File.ReadAllLines(Level1);
            
                for (int y = 0; y < lines.Length; y++)
                {
                   string line = lines[y];

                    for (int x = 0; x < line.Length; x++)
                    {
                    char ch = line[x];

                        switch (ch)
                        {
                            case '#':
                                Wall wall = new Wall();
                                wall.X = x;
                                wall.Y = y;
                                elements.Add(wall);
                            break;

                            case 'r':
                                Rat rat = new Rat();
                                rat.X = x;
                                rat.Y = y;
                                elements.Add(rat);
                            break;

                            case 's':
                                Snake snake = new Snake();
                                snake.X = x;
                                snake.Y = y;    
                                elements.Add(snake);
                            break;

                            case '@':
                                Player player = new Player();
                                player.X = x;
                                player.Y = y;
                                elements.Add(player);
                                this.Player = player;
                            break;



                    }
                }
                }
            
        }
    }
}
