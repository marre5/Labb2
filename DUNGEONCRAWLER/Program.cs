using DUNGEONCRAWLER;
using DUNGEONCRAWLER.Enemies;
using System;

void StartScreen(LevelData levelData)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.DarkRed;
    Console.WriteLine(">>>>>WELCOME TO DUNGEON CRAWLER<<<<<");
    Console.WriteLine("\n> You start with 100HP, if your HP reaches 0, you die.");
    Console.WriteLine("> Watch out for rats and snakes in the dungeon!");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\nUse WASD keys to move your character");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\nWhat's your name? (can be left empty if you want to be anonymous, confirm with ENTER):");
    Console.ResetColor();

    string playerName = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(playerName))
    {
        playerName = "Anonymous";
    }

    if (levelData.Player != null)
    {
        levelData.Player.Name = playerName;
    }

    Console.Clear();
}


while (true)
{
    LevelData levelData = new LevelData();
    levelData.Load("Level1.txt");

    StartScreen(levelData);

    Console.Clear();

    try
    {
        GameLoop game = new GameLoop(levelData);
        game.Run();
    }

    catch (PlayerDead)
    {
    Console.SetCursorPosition(0, 28);
    Console.WriteLine("Press ESC to quit or any other key to try again!");
    var key = Console.ReadKey(true).Key;
    if (key == ConsoleKey.Escape)
    {
        break;
    }
    }
}

internal class PlayerDead : Exception { }


