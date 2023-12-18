
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities
{
    internal class Level2Layout : LevelBuilder
    {


        public Level2Layout()
        {
            GenerateSpecificMap();
            GenerateHoles();
            GenerateObsticle();
            int[,] currentTextureMap = GetTextureMap();
            new Walls(currentTextureMap);
            
        }


        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            GenerateRectangle(12, 9, 0, 0);
            GenerateRectangle(10, 8, 20, 0);
            GenerateRectangle(9, 12, 21, 7);
            GenerateRectangle(5, 8, 13, 0);
            GenerateRectangle(8, 8, 12, 10);
            GenerateRectangle(11, 10, 0, 20);
            GenerateRectangle(5, 8, 13, 22);
            GenerateRectangle(10, 9, 20, 21);

            ////paths
            GenerateRectangle(3, 4, 11, 2);
            GenerateRectangle(4, 4, 17, 2);
            GenerateRectangle(3, 4, 14, 7);
            GenerateRectangle(5, 13, 2, 8);
            GenerateRectangle(7, 4, 6, 12);
            GenerateRectangle(3, 6, 14, 17);
            GenerateRectangle(4, 4, 23, 18);
            GenerateRectangle(4, 4, 17, 24);
            GenerateRectangle(4, 4, 10, 24);
            GenerateRectangle(3, 4, 19, 12);
            return textureMap;

        }
        public int[,] GenerateHoles()
        {
            return textureMap;
        }

        public void GenerateObsticle()
        {
            new GameEntities.ColumnObsticle(100, 10);
        }
     
        
    }
}

