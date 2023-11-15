using System;
using Raylib_cs;

namespace Aventuria
{
	internal static class Program
	{
		public static List<Entity> entityList = new List<Entity>();
		public static int EntityCount {
			get { return entityList.Count; }
		}

		public static Level currentLevel = new Examples.ExampleLevel();	//change this for your default level

		static void Main(string[] args) {
			Raylib.InitWindow(View.windowWidth, View.windowHeight, "Raylib Game");
			Raylib.SetTargetFPS(View.targetFPS);

			Level.Load(currentLevel);
               
			while(!Raylib.WindowShouldClose()) {
				List<Entity> listCopy = new List<Entity>(entityList);	//if an entity gets destroyed, it deletes itself from the entity list. that would cause an error during a foreach loop so we use a copy of the list.

				foreach(Entity e in listCopy) { e.BeginLogic(); }
				foreach(Entity e in listCopy) { e.OnLogic(); }
				foreach(Entity e in listCopy) { e.InternalLogic(); }
				foreach(Entity e in listCopy) { e.EndLogic(); }

				View.Update();

				//TODO - depth sorting (?) - idk if we want it at this moment, sorting the list would take more performance

				Raylib.BeginDrawing();
				Raylib.ClearBackground(Color.RAYWHITE);

					Raylib.BeginMode2D(View.Camera);
						foreach(Entity e in listCopy) { e.BeginDraw(); }
						foreach(Entity e in listCopy) { e.OnDraw(); }
						foreach(Entity e in listCopy) { e.EndDraw(); }
					Raylib.EndMode2D();


					foreach(Entity e in listCopy) { e.BeginGUI(); }
					foreach(Entity e in listCopy) { e.OnGUI(); }
					foreach(Entity e in listCopy) { e.EndGUI(); }

				Raylib.EndDrawing();
			}
			Raylib.CloseWindow();
		}
	}
}