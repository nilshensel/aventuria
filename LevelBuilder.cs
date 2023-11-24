using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace Aventuria
{
    public class LevelBuilder
    {
        public Tiles[] FloorTextures { get; private set; }
        public Tiles WallLeft { get; private set; }
        public Tiles WallRight { get; private set; }
        public Tiles WallUpDown { get; private set; }
        public int[,] textureMap { get; private set; }

        public int Columns { get; private set; }
        public int Rows { get; private set; }

        public LevelBuilder(int columns, int rows)
        {
            Columns = columns;
            Rows = rows;

            FloorTextures = new Tiles[] // Loads tiles form repository
            {
                new Tiles(@"Objects\floor_1.png"),
                new Tiles(@"Objects\floor_2.png"),
                new Tiles(@"Objects\floor_3.png"),
                new Tiles(@"Objects\floor_4.png"),
                new Tiles(@"Objects\floor_5.png"),
                new Tiles(@"Objects\floor_6.png"),
                new Tiles(@"Objects\floor_7.png"),
                new Tiles(@"Objects\floor_8.png"),
            };

            WallLeft = new Tiles(@"Objects\wall_edge_mid_left.png");
            WallRight = new Tiles(@"Objects\wall_edge_mid_right.png");
            WallUpDown = new Tiles(@"Objects\wall_left.png");

            textureMap = GenerateBlankMap();

        }

        private int[,] GenerateBlankMap() //Generates a 2D Array according to the given rows and Columns
        {
            int[,] textureMap = new int[Rows + 1, Columns + 1];
            Random random = new Random();

            for (int y = 0; y <= Columns; y++)
            {
                for (int x = 0; x <= Rows; x++)
                {
                    textureMap[x, y] = 9; // Array gets filled with 9 / 9 stands for blank
                }
            }

            return textureMap;
        }
        public int[,] GenerateRectangle(int rows, int columns, int startY, int startX) // Creates rectangles y and x are for the position of the object and rows and columns are for the size 
        {
            Random random = new Random();

            for (int y = startY; y < startY + rows; y++)
            {
                for (int x = startX; x < startX + columns; x++)
                {
                    if (textureMap[y, x] == 0 || textureMap[y, x] == 1 || textureMap[y, x] == 2) // looks for these numbers because the numbers represent walls so you can create paths by overlapping the walls with floors
                    {
                        { textureMap[y, x] = random.Next(3, 6); } 
                    }
                    else if (x == startX) // Left border
                    {
                        textureMap[y, x] = 2;
                    }
                    else if (x == startX + columns - 1) // Right border
                    {
                        textureMap[y, x] = 1;
                    }
                    else if (y == startY || y == startY + rows - 1) // Top and bottom borders
                    {
                        textureMap[y, x] = 0;
                    }
                    else
                    {
                        textureMap[y, x] = random.Next(3, 6); //Floor
                    }
                }
            }
            return textureMap;
        }

    }

}


