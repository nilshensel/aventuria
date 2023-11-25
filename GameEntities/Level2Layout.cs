using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
<<<<<<<< HEAD:GameEntities/Level2Layout.cs
    internal class Level2Layout : Entity
========
    public class Level1Layout : Entity
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
    {
        private static LevelBuilder levelData;
        private int[,] map;
        private int columns;
        private int rows;
        private Tiles wall_left;
        private Tiles wall_right;
<<<<<<<< HEAD:GameEntities/Level2Layout.cs
        private Tiles wall_top;
========
        private Tiles wall_up_down;
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
        private Tiles wall_down;
        private Tiles[] floorTextures;

        private Vector2 origin;

<<<<<<<< HEAD:GameEntities/Level2Layout.cs
        public Level2Layout()
========
        public Level1Layout()
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
        {
            levelData = new LevelBuilder(columns: 50, rows: 50); // Creates a blank array for the tiles
            map = levelData.textureMap;
            columns = levelData.Columns;
            rows = levelData.Rows;
            wall_left = levelData.WallLeft;
            wall_right = levelData.WallRight;
<<<<<<<< HEAD:GameEntities/Level2Layout.cs
            wall_top = levelData.WallTop;
            wall_down = levelData.WallDown;
========
            wall_up_down = levelData.WallTop;
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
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
<<<<<<<< HEAD:GameEntities/Level2Layout.cs
                    else if (map[y, x] == 4) // Render wall texture on the right edge
========
                    else if (map[y, x] == 0) // Render wall texture on the right edge
                    {
                        Raylib.DrawTexturePro(wall_down.tile, wall_up_down.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (map[y, x] != 9) // Render random floor according to the pattern 
>>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492:GameEntities/Level1Layout.cs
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
