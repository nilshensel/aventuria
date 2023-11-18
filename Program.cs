using System;
using Raylib_cs;

using Aventuria.Methods.Internal;
using Aventuria.Testing;

namespace Aventuria
{
	internal static partial class Program
	{
		public static List<Entity> entityList = new List<Entity>();
		public static SortedList<int, List<Entity>> layerList = new SortedList<int, List<Entity>>(new LayerComparer());


		public static Level currentLevel = new Testing.TestLevel();	//change this for your default level


		//we'll probably want to use random at all times anyway
		public static Random random = new Random();

		static void Main(string[] args) {
			Raylib.InitWindow(View.windowWidth, View.windowHeight, "Raylib Game");
			Raylib.SetTargetFPS(View.targetFPS);

			Level.Load(currentLevel);
            
			while(!Raylib.WindowShouldClose()) {
				//remove entities marked for deletion
				for(int i = entityList.Count-1; i>=0; i--) {
					if(entityList[i].DeleteFlag) {
						IMethod.DestroyEntity(entityList[i]);
					}
				}
				GC.Collect();

				//logic event
				foreach(Entity e in entityList) { e.BeginLogic(); }
				foreach(Entity e in entityList) { e.OnLogic(); }
				foreach(Entity e in entityList) { e.InternalLogic(); }
				foreach(Entity e in entityList) { e.EndLogic(); }

				View.Update();

				//TODO - depth sorting (?) - idk if we want it at this moment, sorting the list would take more performance

				Raylib.BeginDrawing();
				Raylib.ClearBackground(Color.RAYWHITE);

					//draw event
					Raylib.BeginMode2D(View.Camera);
						foreach(List<Entity> layer in layerList.Values) {
							foreach(Entity e in layer) { e.BeginDraw(); }
							foreach(Entity e in layer) { e.OnDraw(); }
							foreach(Entity e in layer) { e.EndDraw(); }
						}
					Raylib.EndMode2D();

					//gui event
					foreach(List<Entity> layer in layerList.Values) {
						foreach(Entity e in layer) { e.BeginGUI(); }
						foreach(Entity e in layer) { e.OnGUI(); }
						foreach(Entity e in layer) { e.EndGUI(); }
					}

				Raylib.EndDrawing();
			}
			Raylib.CloseWindow();
		}
	}
}