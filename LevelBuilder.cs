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
<<<<<<< HEAD
        public Tiles Wall { get; private set; }
        public Tiles WallLeftAddon { get; private set; }
        public Tiles WallRightAddon { get; private set; }
        public Tiles WallTopAddon { get; private set; }
        public Tiles WallDownAddon { get; private set; }
        public Tiles Edge { get;private set; }
=======
        public Tiles WallLeft { get; private set; }
        public Tiles WallRight { get; private set; }
        public Tiles WallTop { get; private set; }
        public Tiles WallDown { get; private set; }
>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492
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
<<<<<<< HEAD
            Wall = new Tiles(aventuriaDirectory + @"\Objects\wall_left.png");
            WallLeftAddon = new Tiles(aventuriaDirectory + @"\Objects\wall_edge_mid_left.png");
            WallRightAddon = new Tiles(aventuriaDirectory + @"\Objects\wall_edge_mid_right.png");
            WallTopAddon = new Tiles(aventuriaDirectory + @"\Objects\wall_top_addon.png");
            WallDownAddon = new Tiles(aventuriaDirectory + @"\Objects\wall_bottom_addon.png");
            Edge = new Tiles(aventuriaDirectory + @"\Objects\edge_down.png");
=======

            WallLeft = new Tiles(aventuriaDirectory + @"\Objects\wall_edge_tshape_left.png");
            WallRight = new Tiles(aventuriaDirectory + @"\Objects\wall_edge_tshape_right.png");
            WallTop = new Tiles(aventuriaDirectory + @"\Objects\wall_top.png");
            WallDown = new Tiles(aventuriaDirectory + @"\Objects\wall_bottom.png");
>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492
            textureMap = GenerateBlankMap();

        }
        #region BlankMap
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
        #endregion

        #region GenerateRectangle
        public int[,] GenerateRectangle(int rows, int columns, int startY, int startX) // Creates rectangles y and x are for the position of the object and rows and columns are for the size 
        {
            Random random = new Random();

            for (int y = startY; y < startY + rows; y++)
            {
                for (int x = startX; x < startX + columns; x++)
                {
                    if (textureMap[y, x] == 1 || textureMap[y, x] == 2 || textureMap[y, x] == 3 || textureMap[y, x] == 4) // looks for these numbers because the numbers represent walls so you can create paths by overlapping the walls with floors
                    {
<<<<<<< HEAD
                        { textureMap[y, x] = random.Next(5, 9); }
                    }
                    else if (x == startX) // Left Addon
=======
                        { textureMap[y, x] = random.Next(5, 8); } 
                    }
                    else if (x == startX) // Left border
                    {
                        textureMap[y, x] = 1;
                    }
                    else if (x == startX + columns - 1) // Right border
>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492
                    {
                        textureMap[y, x] = 2;
                    }
<<<<<<< HEAD
                    else if (x == startX + columns - 1) // Right Addon
                    {
                        textureMap[y, x] = 2;
                    }
                    else if (y == startY) // Top Addon
                    {
                        textureMap[y, x] = 3;

                    }
                    else if (y == startY + rows - 1) // Bottom Addon
=======
                    else if (y == startY ) // Top and bottom borders
                    {
                        textureMap[y, x] = 3;
                        
                    }
                    else if ( y == startY + rows - 1) // Top and bottom borders
>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492
                    {
                        textureMap[y, x] = 4;

                    }
                    else
                    {
<<<<<<< HEAD
                        textureMap[y, x] = random.Next(5, 9); //Floor
=======
                        textureMap[y, x] = random.Next(5, 8); //Floor
>>>>>>> 019b1c22c7ffd7a6ae4f524a42bb5642e230f492
                    }

                }
            }
            return textureMap;
        }
        #endregion

        public int[,] PlaceEntity(int y, int x, int number)
        {
            textureMap[y, x] = number;
            return textureMap;
        }
    }

}


