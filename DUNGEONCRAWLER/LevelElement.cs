using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DUNGEONCRAWLER
{
    abstract class LevelElement
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char CharSymbol { get; set; }
        public ConsoleColor ColorChoice { get; set; }
        public bool discoveredArea { get; set; }
        public void Draw()
        {
        Console.SetCursorPosition(X, Y + 2);

        Console.ForegroundColor = ColorChoice;

        Console.Write(CharSymbol);
        }
    }
}
