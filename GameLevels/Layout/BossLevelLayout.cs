using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameLevels.Layout
{
    internal class BossLevelLayout : LevelBuilder
    {

        public BossLevelLayout()
        {
            GenerateSpecificMap();
            GenerateHoles();
            GenerateObsticle();
            int[,] currentTextureMap = GetTextureMap();
            new Walls(currentTextureMap);
        }

        public int[,] GenerateSpecificMap() //  Generates Map with the help of functions
        {
            GenerateRectangle(19, 25, 6, 5);
            GenerateRectangle(6, 6, 6, 0);
            GenerateRectangle(6, 9, 0, 10);
            GenerateRectangle(2, 5, 5, 12);
            GenerateRectangle(15, 5, 15, 1);
            GenerateRectangle(6, 7, 24, 7);
            GenerateRectangle(6, 7, 24, 15);

            return textureMap;

        }
        public int[,] GenerateHoles()
        {
            return textureMap;
        }
        public int[,] GenerateObsticle()
        {
            return textureMap;
        }
        public override void OnLogic()
        {
            if (Entity.Count(typeof(Enemy)) - Entity.Count(typeof(SecretDoor)) == 0)
            {
                Level.Load(new WinningScreen());
            }
        }


    }
}

