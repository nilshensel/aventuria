using Raylib_cs;

namespace Aventuria
{
    // these settings will be applied once on game start.

    internal static class Defaults
    {
        public static Level DefaultLevel = new GameLevels.Menu();   //the level that gets loaded when the game starts
		
		public static int TargetFPS = 60;		//the fps the game should run at
		
		public static string WindowTitle = "Raylib game";	//the text displayed as the window title
        public static int WindowWidth = 640;    //the window width (and also the view width)
        public static int WindowHeight = 360;   //the window height (and also the view height)

        public static Color BackgroundColor = Color.BLACK;  //the color that is used when the engine clears the canvas


        public static string DirectoryString = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName + "\\";  //the directory of the program as a string (not entirely sure how this works? should be fine though.)
    }
}
