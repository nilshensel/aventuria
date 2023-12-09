using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Aventuria.GameEntities;
using Raylib_cs;

namespace Aventuria
{
    public class LevelBuilder : Entity
    {
        public Tiles[] FloorTextures { get; private set; }
        public Tiles[] Obsticles { get;private set; }

        public int[,] textureMap { get; private set; }

        public int Columns { get; private set; }
        public int Rows { get; private set; }
        public Vector2 origin { get; private set; }

        public LevelBuilder()
        {
            Columns = 30;
            Rows = 30;
            int numberOfFloors = 4;
            FloorTextures = new Tiles[numberOfFloors]; // loading floors

            for (int i = 0; i < numberOfFloors; i++)
            {
                FloorTextures[i] = new Tiles(@"\Objects\floor_" + (i + 1) + ".png");

            }
            Obsticles = new Tiles[2];
            Obsticles[0] = new Tiles(@"\Objects\edge_down.png");
            Obsticles[1] = new Tiles ( @"\Objects\wall_hole_1.png");
            origin = new Vector2();
            View.SetTargetPosition(View.WindowWidth / 2 - FloorTextures[0].FrameWidth, View.WindowHeight / 2 - FloorTextures[0].FrameHeight, true); //Setting coordinate system to the topleft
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
                    

                    if (textureMap[y, x] <= 4 && !(textureMap[y, x] == 0)) // looks for these numbers because the numbers represent walls so you can create paths by overlapping the walls with floors
                    {
                        

                        if ((x == startX || x == startX + columns - 1) && (y == startY || y == startY + rows - 1))

                        {
                            textureMap[y, x] = -1;
                        }
                        else
                            textureMap[y, x] = random.Next(5, 9);
                    }
                    else if (x == startX) // Left border
                    {
                        textureMap[y, x] = 1;

                    }
                    else if (x == startX + columns - 1) // Right border
                    {
                        textureMap[y, x] = 2;
                    }
                    else if (x == startX + columns - 1) // Right Addon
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
                        textureMap[y, x] = random.Next(5, 9); //Floor
                    }

                }
            }
            return textureMap;
        }
        #endregion

        #region PlaceHole
        public int[,] PlaceHole(int y, int x, int number)
        {
            textureMap[y, x] = number;
            return textureMap;
        }
        #endregion

        public int[,] GetTextureMap()
        {
            return textureMap;
        }


        #region BeginDraw
        public override void BeginDraw()
        {
            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                {
                    Rectangle destRec = new Rectangle(x * FloorTextures[0].FrameWidth * 2, y * FloorTextures[0].FrameHeight * 2, FloorTextures[0].FrameWidth * 2, FloorTextures[0].FrameHeight * 2);

                    if (textureMap[y, x] >= 5 && textureMap[y, x] <= 9) // Render random floor according to the pattern 
                    {
                        int index = textureMap[y, x] - 5;
                        Tiles selectedTexture = FloorTextures[index];
                        Raylib.DrawTexturePro(selectedTexture.tile, FloorTextures[0].SourceRectangle, destRec, origin, 0.0f, Color.WHITE);
                    }
                    else if (textureMap[y, x] >= 10)
                    {
                        int index = textureMap[y, x];
                        Tiles selectedTexture = Obsticles[index - 10];
                        Raylib.DrawTexturePro(selectedTexture.tile, FloorTextures[0].SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

                    }
                }
            }
        }
        #endregion 


    }

}



