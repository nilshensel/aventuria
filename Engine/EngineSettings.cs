using Raylib_cs;

namespace Aventuria
{
    // these settings will be applied once on game start.

    internal static class Defaults
    {

        public static Level level1 = new Aventuria.GameLevels.Level1();
        public static Level level2 = new Aventuria.GameLevels.Level2();
        public static Level bossLevel = new Aventuria.GameLevels.BossLevel();
        public static Level DefaultLevel = level1;   //the level that gets loaded when the game starts

        public static int WindowWidth = 640;    //the window width (and also the view width)
        public static int WindowHeight = 360;   //the window height (and also the view height)

        public static Color BackgroundColor = Color.BLACK;  //the color that is used when the engine clears the canvas


        public static string DirectoryString = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName + "\\";  //the directory of the program as a string (not entirely sure how this works? should be fine though.)
    }
}
