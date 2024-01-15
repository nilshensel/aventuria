
using Raylib_cs;

using static Aventuria.Defaults;

using Aventuria.Engine.Helpers;

namespace Aventuria
{
	internal static partial class Program
	{
		public static List<Entity> entityList = new List<Entity>();	//entities
		public static SortedList<int, List<Entity>> layerList = new SortedList<int, List<Entity>>(new LayerComparer());	//layers

		public static Level currentLevel = DefaultLevel; //engine settings have been moved to EngineSettings.cs! set the default level there and do not change anything in this file!
														 // if there's a setting missing for something that you want changed tell me before changing anything in this file!
		
		public static bool GameShouldClose = false;	//when this is set to 'true' the window will be closed after finishing the current game loop
		public static void CloseGame() { GameShouldClose = true; }	//method for simplicity

		static void Main(string[] args) {
			View.WindowInit();
			Raylib.InitAudioDevice();
            Level.Load(currentLevel);

			while(!GameShouldClose) {
				
				//closing window via raylib
				if(Raylib.WindowShouldClose()) {
					GameShouldClose = true;
					break;
				}

				//switching to fullscreen
				if(Raylib.IsKeyPressed(KeyboardKey.KEY_F11)) View.ToggleFullscreen();
				if(Raylib.IsKeyDown(KeyboardKey.KEY_LEFT_ALT) && Raylib.IsKeyPressed(KeyboardKey.KEY_ENTER)) View.ToggleFullscreen();

				List<Entity> copyList = new List<Entity>(entityList);

				//logic event
				foreach(Entity e in copyList) { e.BeginLogic(); }
				foreach(Entity e in copyList) { e.OnLogic(); }
				foreach(Entity e in copyList) { e.InternalLogic(); }
				foreach(Entity e in copyList) { e.EndLogic(); }

				View.Update();
				
				Raylib.BeginDrawing();
				Raylib.ClearBackground(BackgroundColor);

					//draw event
					Raylib.BeginMode2D(View.Camera);
						foreach(List<Entity> layer in layerList.Values) {
							foreach(Entity e in layer) { e.BeginDraw(); }
							foreach(Entity e in layer) { e.OnDraw(); }
							foreach(Entity e in layer) { e.EndDraw(); }
						}
					Raylib.EndMode2D();

					//gui event
					Raylib.BeginMode2D(View.GuiCamera);
						foreach(List<Entity> layer in layerList.Values) {
							foreach(Entity e in layer) { e.BeginGUI(); }
							foreach(Entity e in layer) { e.OnGUI(); }
							foreach(Entity e in layer) { e.EndGUI(); }
						}
					Raylib.EndMode2D();

				Raylib.EndDrawing();
			}
            Raylib.CloseAudioDevice();
            Raylib.CloseWindow();
		}
	}
}