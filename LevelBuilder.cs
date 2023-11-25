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
        public Tiles WallTop { get; private set; }
        public Tiles WallDown { get; private set; }
        public int[,] textureMap { get; private set; }

        public int Columns { get; private set; }
        public int Rows { get; private set; }

        public LevelBuilder(int columns, int rows)
        {
            Columns = columns;
            Rows = rows;
            string aventuriaDirectory = Directory.GetCurrentDirectory(); //looking for individuall directory
            int levelsToGoUp = 3; // Define how many levels to go up

            for (int i = 0; i < levelsToGoUp; i++) // has to back down the paths
            {
                aventuriaDirectory = Directory.GetParent(aventuriaDirectory).FullName;
            }

            int numberOfFloors = 4;
            FloorTextures = new Tiles[numberOfFloors]; // loading floors

            for (int i = 0; i < numberOfFloors; i++)
            {
                FloorTextures[i] = new Tiles(aventuriaDirectory + @"\Objects\floor_" + (i + 1) + ".png");
            }

            WallLeft = new Tiles(aventuriaDirectory + @"\Objects\wall_edge_tshape_left.png");
            WallRight = new Tiles(aventuriaDirectory + @"\Objects\wall_edge_tshape_right.png");
            WallTop = new Tiles(aventuriaDirectory + @"\Objects\wall_top.png");
            WallDown = new Tiles(aventuriaDirectory + @"\Objects\wall_bottom.png");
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
                    textureMap[x, y] = 0; // Array gets filled with 9 / 9 stands for blank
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
                    if (textureMap[y, x] == 1 || textureMap[y, x] == 2 || textureMap[y, x] == 3 || textureMap[y, x] == 4) // looks for these numbers because the numbers represent walls so you can create paths by overlapping the walls with floors
                    {
                        { textureMap[y, x] = random.Next(5, 8); } 
                    }
                    else if (x == startX) // Left border
                    {
                        textureMap[y, x] = 1;
                    }
                    else if (x == startX + columns - 1) // Right border
                    {
                        textureMap[y, x] = 2;
                    }
                    else if (y == startY ) // Top and bottom borders
                    {
                        textureMap[y, x] = 3;
                        
                    }
                    else if ( y == startY + rows - 1) // Top and bottom borders
                    {
                        textureMap[y, x] = 4;

                    }
                    else
                    {
                        textureMap[y, x] = random.Next(5, 8); //Floor
                    }

                }
            }
            return textureMap;
        }

    }

}


