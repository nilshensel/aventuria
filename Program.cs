
using Raylib_cs;

using static Aventuria.Defaults;
using Aventuria.Helpers;
using Aventuria.Enemies;
using Aventuria.Engine.Methods;

namespace Aventuria
{
    internal static partial class Program
    {
        public static List<Entity> entityList = new List<Entity>();

        public static SortedList<int, List<Entity>> layerList = new SortedList<int, List<Entity>>(new LayerComparer());

        public static Level currentLevel = DefaultLevel; //engine settings have been moved to EngineSettings.cs! set the default level there and do not change anything in this file!
                                                         // if there's a setting missing for something that you want changed tell me before changing anything in this file!
        static void Main(string[] args)
        {
            Raylib.InitWindow(View.windowWidth, View.windowHeight, "Raylib Game");
            Raylib.SetTargetFPS(View.targetFPS);

            Level.Load(currentLevel);

             View.followEntity = EntitySpawner.player;

            while (!Raylib.WindowShouldClose())
            {
                List<Entity> copyList = new List<Entity>(entityList);

                //logic event
                foreach (Entity e in copyList) { e.BeginLogic(); }
                foreach (Entity e in copyList) { e.OnLogic(); }
                foreach (Entity e in copyList) { e.InternalLogic(); }
                foreach (Entity e in copyList) { e.EndLogic(); }

                View.Update();

                Raylib.BeginDrawing();
                Raylib.ClearBackground(BackgroundColor);

                //draw event
                Raylib.BeginMode2D(View.Camera);
                foreach (List<Entity> layer in layerList.Values)
                {
                    foreach (Entity e in layer) { e.BeginDraw(); }
                    foreach (Entity e in layer) { e.OnDraw(); }
                    foreach (Entity e in layer) { e.EndDraw(); }
                }
                Raylib.EndMode2D();

                //gui event
                foreach (List<Entity> layer in layerList.Values)
                {
                    foreach (Entity e in layer) { e.BeginGUI(); }
                    foreach (Entity e in layer) { e.OnGUI(); }
                    foreach (Entity e in layer) { e.EndGUI(); }
                }

                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();
        }
    }
}