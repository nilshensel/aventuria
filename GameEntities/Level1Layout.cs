using Aventuria.GameEntities.Obsticle;
using Raylib_cs;
using System;
using System.Numerics;



namespace Aventuria.GameEntities
{
    internal class Level1Layout : LevelBuilder
    {
        public Level1Layout()
        {
            GenerateSpecificMap();
            GenerateHoles();
            GenerateObsticle();
            int[,] currentTextureMap = GetTextureMap();
            new Walls(currentTextureMap);
        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            GenerateRectangle(6, 8, 0, 0);
            GenerateRectangle(12, 8, 0, 18);
            GenerateRectangle(16, 6, 0, 9);
            GenerateRectangle(7, 7, 9, 0);
            GenerateRectangle(11, 18, 18, 3);
            GenerateRectangle(6, 9, 13, 16);
            GenerateRectangle(5, 5, 22, 22);

            //paths
            GenerateRectangle(6, 4, 23, 0);
            GenerateRectangle(3, 4, 11, 20);
            GenerateRectangle(3, 3, 23, 20);
            GenerateRectangle(6, 5, 0, 14);
            GenerateRectangle(5, 4, 11, 6);
            GenerateRectangle(4, 4, 15, 6);
            GenerateRectangle(4, 3, 1, 7);
            GenerateRectangle(5, 4, 5, 2);
            return textureMap;

        }
        public int[,] GenerateHoles()
        {
            //PlaceHole(24, 3, 10);
            //for (int i = 25; i <= 27; i++)
            //{
            //    PlaceHole(i, 3, 0);
            //}
            //PlaceHole(12, 1, 10);
            //PlaceHole(12, 2, 10);
            //PlaceHole(13, 3, 0);
            //PlaceHole(14, 3, 0);
            //for (int i = 10; i <= 13; i++)
            //{
            //    PlaceHole(10, i, 10);
            //}
            //PlaceHole(24, 20, 11);

            return textureMap;
        }

        public void GenerateObsticle()
        {
            new ColumnObsticle(192, 330);
            new ColumnObsticle(178, 330);
            new ColumnObsticle(192, 345);
            new ColumnObsticle(176, 345);
            new HoleObsticle(100, 200);
            new Chest(384, 382);
        }


    }
}