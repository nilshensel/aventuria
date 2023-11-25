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
        private int[,] map;
        private int columns;
        private int rows;
        private Tiles wall_left;
        private Tiles wall_right;
        private Tiles wall_top;
        private Tiles wall_down;
        private Tiles[] floorTextures;
        private Tiles Blank;
        private Vector2 origin;

        public Level2Layout()
        {
            levelData = new LevelBuilder(columns: 50, rows: 50); // Creates a blank array for the tiles
            map = levelData.textureMap;
            columns = levelData.Columns;
            rows = levelData.Rows;
            wall_left = levelData.WallLeft;
            wall_right = levelData.WallRight;
            wall_top = levelData.WallTop;
            wall_down = levelData.WallDown;
            floorTextures = levelData.FloorTextures;
            origin = new Vector2();
            map = GenerateSpecificMap();
            View.SetTargetPosition(View.windowWidth / 2 - wall_left.FrameWidth, View.windowHeight / 2 - wall_left.FrameHeight, true); //Setting coordinate system to the topleft

        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            levelData.GenerateRectangle(8, 8, 1, 0);
            levelData.GenerateRectangle(15, 12, 15, 0);
            levelData.GenerateRectangle(15, 18, 15, 13);
            levelData.GenerateRectangle(6, 6, 8, 20);
            levelData.GenerateRectangle(4, 3, 18, 11); // Paths has to be connected to a wall 
            levelData.GenerateRectangle(8, 4, 8, 2);
            levelData.GenerateRectangle(3, 4, 13, 21);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(map[i, j] + " ");
                }
                Console.WriteLine();
            }

            return map;

        }

        public override void BeginDraw()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    Rectangle destRec = new Rectangle(x * wall_left.FrameWidth * 2, y * wall_left.FrameHeight * 2, wall_left.FrameWidth * 2, wall_left.FrameHeight * 2);

                    if (map[y, x] == 2) // Render wall texture on the bottom edge
                    {
                        Raylib.DrawTexturePro(wall_right.tile, wall_right.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] == 1) // Render wall texture on the top edge
                    {
                        Raylib.DrawTexturePro(wall_left.tile, wall_top.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] == 3) // Render wall texture on the right edge
                    {
                        Raylib.DrawTexturePro(wall_top.tile, wall_top.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] == 4) // Render wall texture on the right edge
                    {
                        Raylib.DrawTexturePro(wall_down.tile, wall_top.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] != 0) // Render random floor according to the pattern 
                    {
                        int index = map[y, x] - 4;
                        Tiles selectedTexture = floorTextures[index];
                        Raylib.DrawTexturePro(selectedTexture.tile, wall_top.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                }
            }
        }
    }
}
