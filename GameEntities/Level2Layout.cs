using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class Level2Layout : Entity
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
        private Tiles[] obsticles;
        private Vector2 origin;
        public Level2Layout()
        {
            levelData = new LevelBuilder(columns: 30, rows: 30); // Creates a blank array for the tiles
            map = levelData.textureMap;
            columns = levelData.Columns;
            rows = levelData.Rows;
            wall = levelData.Wall;
            wall_left_addon = levelData.WallLeftAddon;
            wall_right_addon = levelData.WallRightAddon;
            wall_top_addon = levelData.WallTopAddon;
            wall_down_addon = levelData.WallDownAddon;
            floorTextures = levelData.FloorTextures;
            obsticles = levelData.Obsticles;
            origin = new Vector2();
            map = GenerateSpecificMap();
            View.SetTargetPosition(View.windowWidth / 2 - wall.FrameWidth, View.windowHeight / 2 - wall.FrameHeight, true); //Setting coordinate system to the topleft
            GenerateHoles();
            GenerateObsticle();
        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            levelData.GenerateRectangle(12, 9, 0, 0);
            levelData.GenerateRectangle(10, 8, 20, 0);
            levelData.GenerateRectangle(9, 12, 21, 7);
            levelData.GenerateRectangle(5, 8, 13, 0);
            levelData.GenerateRectangle(8, 8, 12, 10);
            levelData.GenerateRectangle(11, 10, 0, 20);
            levelData.GenerateRectangle(5, 8, 13, 22);
            levelData.GenerateRectangle(10, 9, 20, 21);


            ////paths
            levelData.GenerateRectangle(3, 4, 11, 2);
            levelData.GenerateRectangle(4, 4, 17, 2);
            levelData.GenerateRectangle(3, 4, 14, 7);
            levelData.GenerateRectangle(5, 13, 2, 8);
            levelData.GenerateRectangle(7, 4, 6, 12);
            levelData.GenerateRectangle(3, 6, 14, 17);
            levelData.GenerateRectangle(4, 4, 23, 18);
            levelData.GenerateRectangle(4, 4, 17, 24);
            levelData.GenerateRectangle(4, 4, 10, 24);
            levelData.GenerateRectangle(3, 4, 19, 12);
            return map;

        }
        public int[,] GenerateHoles()
        {
            return map;
        }

        public void GenerateObsticle()
        {
            new GameEntities.ColumnObsticle(10, 10);
        }
        public override void BeginDraw()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    Rectangle destRec = new Rectangle(x * wall.FrameWidth * 2, y * wall.FrameHeight * 2, wall.FrameWidth * 2, wall.FrameHeight * 2);

                    if (map[y, x] == 2 || map[y, x] == 1 || map[y, x] == 3 || map[y, x] == 4 || map[y, x] == -1) // Render wall texture on the right
                    {
                        Raylib.DrawTexturePro(wall.tile, wall.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                        if (map[y, x] == 2) // Render wall texture on the right
                        {
                            Raylib.DrawTexturePro(wall_right_addon.tile, wall_right_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        }
                        else if (map[y, x] == 1) // Render wall texture on the left
                        {
                            Raylib.DrawTexturePro(wall_left_addon.tile, wall_left_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        }
                        if (map[y, x] == 1 && map[y, x + 1] == 3 && (map[y + 1, x] == 1 || map[y + 1, x] == -1) || map[y, x] == 2 && (map[y, x - 1] == 3 || map[y, x - 1] == -1) && map[y, x + 1] == 0 || map[y, x] == 3 || (map[y, x + 1] == 3 && map[y, x] == -1 && map[y, x - 1] < 5 && x > 0))
                        {
                            Raylib.DrawTexturePro(wall_top_addon.tile, wall_top_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                        }
                        else if (map[y, x] == 1 && map[y, x + 1] == 4 && (map[y - 1, x] == 1 || map[y - 1, x] == -1) && y > 0 || map[y, x] == 2 && (map[y, x - 1] == 4 || map[y + 1, x] == 0) && map[y, x + 1] == 0 || map[y, x] == 4 || (map[y, x + 1] == 4 && map[y, x] == -1 && map[y, x - 1] < 5 && x > 0))
                        {
                            Raylib.DrawTexturePro(wall_down_addon.tile, wall_top_addon.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                        }


                    }
                    else if (map[y, x] >= 5 && map[y, x] <= 9) // Render random floor according to the pattern 
                    {
                        int index = map[y, x] - 5;
                        Tiles selectedTexture = floorTextures[index];
                        Raylib.DrawTexturePro(selectedTexture.tile, wall.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] >= 10)
                    {
                        int index = map[y, x];
                        Tiles selectedTexture = obsticles[index - 10];
                        Raylib.DrawTexturePro(selectedTexture.tile, wall.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                    }
                }
            }
        }
    }
}

