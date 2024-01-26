using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels.Layout.Interface;
using Raylib_cs;
using System;
using System.Numerics;



namespace Aventuria.GameLevels.Layout
{
    internal class Level1Layout : LevelBuilder
    {
        Walls walls;
        public Level1Layout()
        {
            GenerateSpecificMap();
            GenerateObsticle();
            int[,] currentTextureMap = GetTextureMap();
            walls = new Walls(currentTextureMap);
            new LevelInterface(new Items.HealthPack(0,0));

        }
        public int[,] GenerateSpecificMap() // generates Map with the help of functions
        {
            GenerateRectangle(6, 8, 0, 0);
            GenerateRectangle(12, 8, 0, 18);
            GenerateRectangle(16, 6, 0, 9);
            GenerateRectangle(7, 7, 9, 0);
            GenerateRectangle(11, 18, 18, 3);
            GenerateRectangle(6, 9, 13, 16);

            //paths
            GenerateRectangle(6, 4, 23, 0);
            GenerateRectangle(3, 4, 11, 20);
            GenerateRectangle(6, 5, 0, 14);
            GenerateRectangle(5, 4, 11, 6);
            GenerateRectangle(4, 4, 15, 6);
            GenerateRectangle(4, 3, 1, 7);
            GenerateRectangle(5, 4, 5, 2);
            return textureMap;

        }
        public override int[,] GenerateSecretRoom(int y, int x) // generates secret room if door is destroyed
        {
            walls.Destroy(); // have to destroy the walls so you can walk through it
            GenerateRectangle(5, 5, 22, 22);
            GenerateRectangle(3, 3, 23, 20);
			new Chest(25, 24);
			new SavePoint(23, 21);
            textureMap[y, x] = 5; // replacing wall entity with a floor tile
            walls = new Walls(textureMap); // generates all walls again
            return textureMap;
        }

        public void GenerateObsticle() // genarating all obsticle
        {
            #region Columns
            new ColumnObsticle(12, 21);
            new ColumnObsticle(11, 21);
            new ColumnObsticle(12, 22);
            new ColumnObsticle(11, 22);
            new ColumnObsticle(5, 0);
            new ColumnObsticle(4, 0);
            new ColumnObsticle(23, 1);
            new ColumnObsticle(23, 2);
            new ColumnObsticle(23, 6);
            new ColumnObsticle(23, 7);
            new ColumnObsticle(7, 11);
            new ColumnObsticle(8, 11);
            new ColumnObsticle(6, 24);
            new ColumnObsticle(6, 25);
            new ColumnObsticle(17, 24);
            new ColumnObsticle(17, 25);
            #endregion
            #region Holes
            new HoleObsticle(3, 24, 0);
            for (int i = 25; i <= 27; i++)
            {
                new HoleObsticle(3, i, 1);
            }
            new HoleObsticle(1, 12,0);
            new HoleObsticle(2, 12,0);
            new HoleObsticle(3, 13,0);
            new HoleObsticle(3, 14, 1);
            for (int i = 10; i <= 13; i++)
            {
                new HoleObsticle(i, 10,0);
            }
			#endregion

			new Door(2, 0, new Level2());

            #region Spikes
            for (int i = 0; i < 2; i++)
            {
                new Spike(7, 2 + i);
                new Spike(8, 2 + i);
                new Spike(9, 2 + i);

                new Spike(3, 6 + i);
                new Spike(4, 6 + i);
                new Spike(7 + i, 13 + i);
                new Spike(21 + i, 11 + i);
            }
            for (int i = 0; i < 9; i++)
            {
                new Spike(4 + i, 19 + i);
            }
			#endregion
			#region Destroyable Obsticles
			EntitySpawner.currentLevelDestroyableObsticles = null;
			EntitySpawner.currentLevelDestroyableObsticles = new DestroyableObsticle[]{ // store newly created obsticles for save/load system 
			    new SecretDoor(20, 24, this),
				new Barrel(13, 3),
				new Barrel(18, 2),
				new Barrel(18, 15),
				new Barrel(22, 16),
				new Barrel(6, 20),
				new Barrel(9, 25)
			};
			#endregion
		}
	}
}