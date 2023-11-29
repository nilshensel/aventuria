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
        public int[,] textureMap { get; private set; }

        public Level2Layout()
        {
            levelData = new LevelBuilder(); // Creates a blank array for the tiles
            textureMap = GenerateSpecificMap();
            GenerateHoles();
            GenerateObsticle();
            levelData.BeginDraw();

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
            return textureMap;

        }
        public int[,] GenerateHoles()
        {
            return textureMap;
        }

        public void GenerateObsticle()
        {
            new GameEntities.ColumnObsticle(10, 10);
        }
     
        
    }
}

