using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class Level1Layout : Entity
    {
        private static LevelBuilder levelData;
        internal int[,] map;
        internal int columns;
        internal int rows;
        private Tiles wall;
        private Tiles wall_left_addon;
        private Tiles wall_right_addon;
        private Tiles wall_top_addon;
        private Tiles wall_down_addon;

        private Tiles[] floorTextures;
        private Tiles Blank;
        private Vector2 origin;

<<<<<<<< HEAD:GameEntities/Level2Layout.cs
        public Level2Layout()
========
        public Level1Layout()
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
        {
            levelData = new LevelBuilder(columns: 60, rows: 60); // Creates a blank array for the tiles
            map = levelData.textureMap;
            columns = levelData.Columns;
            rows = levelData.Rows;
            wall = levelData.Wall;
            wall_left_addon = levelData.WallLeftAddon;
            wall_right_addon = levelData.WallRightAddon;
            wall_top_addon = levelData.WallTopAddon;
            wall_down_addon = levelData.WallDownAddon;
            floorTextures = levelData.FloorTextures;
            origin = new Vector2();
            map = GenerateSpecificMap();
            View.SetTargetPosition(View.windowWidth / 2 - wall.FrameWidth, View.windowHeight / 2 - wall.FrameHeight, true); //Setting coordinate system to the topleft

        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            levelData.GenerateRectangle(8, 8, 1, 0);
            levelData.GenerateRectangle(15, 12, 15, 0);
            levelData.GenerateRectangle(15, 18, 15, 13);
            levelData.GenerateRectangle(6, 8, 8, 19);
            levelData.GenerateRectangle(4, 3, 18, 11); // Paths has to be connected to a wall 
            levelData.GenerateRectangle(8, 4, 8, 2);
            levelData.GenerateRectangle(3, 4, 13, 21);

            return map;

        }
        public int[,] GetMap()
                {
            return map;
            }

        public LevelBuilder GetLevelBuilderInstance()
        {
            return levelData; // Return the instance of LevelBuilder
        }

        public override void BeginDraw()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    Rectangle destRec = new Rectangle(x * wall.FrameWidth * 2, y * wall.FrameHeight * 2, wall.FrameWidth * 2, wall.FrameHeight * 2);

                    if (map[y, x] == 2 || map[y, x] == 1 || map[y, x] == 3 || map[y, x] == 4) // Render wall texture on the right
                    {
                        Raylib.DrawTexturePro(wall.tile, wall.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                        if (map[y, x] == 2) // Render wall texture on the right
                    {
                            Raylib.DrawTexturePro(wall_right_addon.tile, wall_right_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                        else if (map[y, x] == 1) // Render wall texture on the left
                    {
                            Raylib.DrawTexturePro(wall_left_addon.tile, wall_top_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                        if (map[y, x] == 1 && map[y, x + 1] == 3 && map[y + 1, x] == 1 || map[y, x] == 2 && map[y, x - 1] == 3 && map[y + 1, x] == 2 || map[y, x] == 3)
                    {
                            Raylib.DrawTexturePro(wall_top_addon.tile, wall_top_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                        else if (map[y, x] == 4 || map[y, x] == 1 && map[y, x + 1] == 4 && map[y - 1, x] == 1 || map[y, x] == 2 && map[y, x - 1] == 4 && map[y - 1, x] == 2) // Render wall texture on the bottom
                    {
                            Raylib.DrawTexturePro(wall_down_addon.tile, wall_top_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                    }
                    else if (map[y, x] != 9) // Render random floor according to the pattern 
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
                    {
                        Raylib.DrawTexturePro(wall_down.tile, wall_top.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] == 5 || map[y, x] == 6 || map[y, x] == 7 || map[y, x] == 8 || map[y, x] == 9) // Render random floor according to the pattern 
                    {
                        int index = map[y, x] - 5;
                        Tiles selectedTexture = floorTextures[index];
                        Raylib.DrawTexturePro(selectedTexture.tile, wall.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                }
            }
        }
    }
}
