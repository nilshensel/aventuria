using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class Level1Layout : LevelBuilder
    {
        private static LevelBuilder levelData;
        public int[,] textureMap { get; private set; }

        public Level1Layout()
        {
            levelData = new LevelBuilder(); // Creates a blank array for the tiles
            textureMap = GenerateSpecificMap();
            GenerateHoles();
            GenerateObsticle();
            levelData.BeginDraw();

        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            levelData.GenerateRectangle(6, 8, 0, 0);
            levelData.GenerateRectangle(12, 8, 0, 18);
            levelData.GenerateRectangle(16, 6, 0, 9);
            levelData.GenerateRectangle(7, 7, 9, 0);
            levelData.GenerateRectangle(11, 18, 18, 3);
            levelData.GenerateRectangle(6, 9, 13, 16);
            levelData.GenerateRectangle(5, 5, 22, 22);

            //paths
            levelData.GenerateRectangle(6, 4, 23, 0);
            levelData.GenerateRectangle(3, 4, 11, 20);
            levelData.GenerateRectangle(3, 3, 23, 20);
            levelData.GenerateRectangle(6, 5, 0, 14);
            levelData.GenerateRectangle(5, 4, 11, 6);
            levelData.GenerateRectangle(4, 4, 15, 6);
            levelData.GenerateRectangle(4, 3, 1, 7);
            levelData.GenerateRectangle(5, 4, 5, 2);
            return textureMap;

        }
        public int[,] GenerateHoles()
        {
            levelData.PlaceHole(24, 3, 10);
            for (int i = 25; i <= 27; i++)
            {
                levelData.PlaceHole(i, 3, 0);
            }
            levelData.PlaceHole(12, 1, 10);
            levelData.PlaceHole(12, 2, 10);
            levelData.PlaceHole(13, 3, 0);
            levelData.PlaceHole(14, 3, 0);
            for (int i = 10; i <= 13; i++)
            {
                levelData.PlaceHole(10, i, 10);
            }
            levelData.PlaceHole(24, 20, 11);

            return textureMap;
        }

        public void GenerateObsticle()
        {
            new ColumnObsticle(385, 660);
            new ColumnObsticle(352, 660);
            new ColumnObsticle(385, 690);
            new ColumnObsticle(352, 690);
            new Chest(768, 765);
        }

    }
}