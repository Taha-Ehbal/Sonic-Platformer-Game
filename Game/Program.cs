using System;
namespace Faster_Game
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var game = new Game1()) // Game1 is your game class
            {
                game.Run(); // This is the method that starts the game loop
            }
        }
    }
}