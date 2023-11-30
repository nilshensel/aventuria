using Raylib_cs;
using Aventuria;

namespace EngineSettings
{
	// these settings will be applied once on game start.
	
	internal static class Defaults {

		public static Level DefaultLevel = new Aventuria.GameLevels.Level1();	//the level that gets loaded when the game starts

		public static int WindowWidth = 640;	//the window width (and also the view width)
		public static int WindowHeight = 360;	//the window height (and also the view height)

		public static Color BackgroundColor = Color.BLACK;	//the color that is used when the engine clears the canvas

	}
}
