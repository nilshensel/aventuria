using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class BossLevelLayout : Entity
    {
        private static LevelBuilder levelData;
        public int[,] textureMap { get; private set; }

        public BossLevelLayout()
        {
            levelData = new LevelBuilder(); // Creates a blank array for the tiles
            textureMap = GenerateSpecificMap();
            GenerateHoles();
            levelData.BeginDraw();

        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            levelData.GenerateRectangle(19, 25, 6, 5);
            levelData.GenerateRectangle(6, 6, 6, 0);
            levelData.GenerateRectangle(6, 9, 0, 10);
            levelData.GenerateRectangle(2, 5, 5, 12);
            levelData.GenerateRectangle(15, 5, 15, 1);
            levelData.GenerateRectangle(6, 7, 24, 7);
            levelData.GenerateRectangle(6, 7, 24, 15);


            return textureMap;

        }
        public int[,] GenerateHoles()
        {
            return textureMap;
        }

      
        
    }
}

