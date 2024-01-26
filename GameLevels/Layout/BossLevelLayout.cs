using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels.Layout.Interface;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameLevels.Layout
{
    internal class BossLevelLayout : LevelBuilder
    {

        public BossLevelLayout()
        {
            GenerateSpecificMap();
            GenerateObsticle();
            int[,] currentTextureMap = GetTextureMap();
            new Walls(currentTextureMap);
            new LevelInterface();
        }
        public int[,] GenerateSpecificMap() // generates map with the help of functions
        {
            GenerateRectangle(19, 24, 6, 5);
            GenerateRectangle(6, 6, 6, 0);
            GenerateRectangle(6, 9, 0, 10);
            GenerateRectangle(2, 5, 5, 12);
            GenerateRectangle(15, 5, 15, 1);
            GenerateRectangle(6, 7, 24, 7);
            GenerateRectangle(6, 7, 24, 15);
            return textureMap;
        }
        public void GenerateObsticle() // genarating all obsticle
        {
            #region Columns
            new ColumnObsticle(1, 6);
            new ColumnObsticle(6, 6);
            new ColumnObsticle(11, 6);
            new ColumnObsticle(17, 6);
            new ColumnObsticle(22, 6);
            new ColumnObsticle(27, 6);
            new ColumnObsticle(11, 10);
            new ColumnObsticle(17, 10);
            new ColumnObsticle(11, 14);
            new ColumnObsticle(17, 14);
            new ColumnObsticle(22, 12);
            new ColumnObsticle(6, 18);
            new ColumnObsticle(22, 19);
            new ColumnObsticle(2, 23);
            new ColumnObsticle(5, 23);
            new ColumnObsticle(8, 23);
            new ColumnObsticle(12, 23);
            new ColumnObsticle(16, 23);
            new ColumnObsticle(20, 23);
            new ColumnObsticle(8, 27);
            new ColumnObsticle(12, 27);
            #endregion
            #region Barrel
            for (int i = 0; i < 3; i++)
            {
                new Barrel(2 + i, 28);
                new Barrel(20, 27 - i);
            }
            new Barrel(3, 27);
            new Barrel(19, 27);
            for(int i = 0; i < 5; i++)
            {
                new Barrel(16 + i, 28);
            }
            #endregion
            #region Spikes
            for(int i = 0; i < 5; i++)
            {
                new Spike(12 + i, 11 + i);
                new Spike(16 - i, 11 + i);
            }
            #endregion
        }
        public override void OnLogic()
        {
            if (Entity.Count(typeof(Enemy)) - Entity.Count(typeof(SecretDoor)) == 0)
            {
                EntitySpawner.player.Destroy();
                Level.Load(new WinningScreen());
            }
        }
    }
}

