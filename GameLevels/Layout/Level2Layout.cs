using Aventuria.GameEntities;
using Aventuria.GameEntities.Obsticle;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameLevels.Layout
{
    internal class Level2Layout : LevelBuilder
    {

        Walls walls;

        public Level2Layout()
        {
            GenerateSpecificMap();
            GenerateObsticle();
            int[,] currentTextureMap = GetTextureMap();
            walls = new Walls(currentTextureMap);

        }


        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            GenerateRectangle(12, 9, 0, 0);
            GenerateRectangle(10, 8, 20, 0);
            GenerateRectangle(9, 12, 21, 7);
            GenerateRectangle(5, 8, 13, 0);
            GenerateRectangle(8, 8, 12, 10);
            GenerateRectangle(11, 10, 0, 20);
            GenerateRectangle(10, 9, 20, 21);

            ////paths
            GenerateRectangle(3, 4, 11, 2);
            GenerateRectangle(4, 4, 17, 2);
            GenerateRectangle(3, 4, 14, 7);
            GenerateRectangle(5, 13, 2, 8);
            GenerateRectangle(7, 4, 6, 12);
            GenerateRectangle(4, 4, 23, 18);
            GenerateRectangle(3, 4, 19, 12);
            return textureMap;

        }
        public override int[,] GenerateSecretRoom(int y, int x)
        {
            walls.Destroy();
            GenerateRectangle(3, 6, 14, 17);
            GenerateRectangle(7, 8, 12, 22);
            new Chest(16 * 28, 16 * 15);
            textureMap[y, x] = 5;
            walls = new Walls(textureMap);
            return textureMap;
        }

        public void GenerateObsticle()
        {
            for (int i = 1; i <= 3; i++)
            {
                new HoleObsticle(i, 4);
                new HoleObsticle(4, i);

                new HoleObsticle(2, 13 + i);
                new HoleObsticle(i, 25 + i);
            }
            for (int i = 1; i <= 2; i++)
            {
                new HoleObsticle(5 + i, 6);
            }
            for (int i = 1; i <= 4; i++)
            {
                new HoleObsticle(5, i + 6);

                new HoleObsticle(22 + i, 6);
                new HoleObsticle(22 + i, 5);
                new HoleObsticle(22 + i, 4);

                new HoleObsticle(23 + i, 23);
                new HoleObsticle(23 + i, 25);
                new HoleObsticle(23 + i, 24);

            }
            new SecretDoor(17, 15, this);
            new Door(13, 1, this, new BossLevel());

        }
    }
}

