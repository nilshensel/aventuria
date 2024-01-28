using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels.Layout.Interface;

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
            new LevelInterface();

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

            //paths
            GenerateRectangle(3, 4, 11, 2);
            GenerateRectangle(4, 4, 17, 2);
            GenerateRectangle(3, 4, 14, 7);
            GenerateRectangle(5, 13, 2, 8);
            GenerateRectangle(7, 4, 6, 12);
            GenerateRectangle(4, 4, 23, 18);
            GenerateRectangle(3, 4, 19, 12);
            return textureMap;

        }
        public override int[,] GenerateSecretRoom(int y, int x) // generates secret room if door is destroyed
        {
			EntitySpawner.SecretDoorDestroyed = true;

			walls.Destroy(); // have to destroy the walls so you can walk through it
            GenerateRectangle(3, 6, 14, 17);
            GenerateRectangle(7, 8, 12, 22);
			new Chest(28, 15);
            new SavePoint(24, 11);
            new Barrel(23, 17);
            new Barrel(24, 17);
            textureMap[y, x] = 5; // replacing wall entity with a floor tile
            walls = new Walls(textureMap); // generates all walls again
            return textureMap;
        }

        public void GenerateObsticle()
        {
            #region HoleObsticle
            new HoleObsticle(5, 7, 0);

            for (int i = 1; i <= 3; i++)
            {
                new HoleObsticle(i, 4, 0);

                new HoleObsticle(i, 25 + i, 0);
                new HoleObsticle(5, i + 7, 1);

            }
            new HoleObsticle(2, 14, 0);
            new HoleObsticle(4, 1, 0);

            for (int i = 1; i <= 2; i++)
            {
                new HoleObsticle(4,1 + i, 1);

                new HoleObsticle(5 + i, 6, 0);
                new HoleObsticle(2, 14 + i, 1);

            }
            new HoleObsticle(5, 7, 0);
            for (int i = 1; i <= 4; i++)
            {
                new HoleObsticle(22 + i, 6, 1);
                new HoleObsticle(22 + i, 5, 1);
                new HoleObsticle(22 + i, 4, 0);

                new HoleObsticle(23 + i, 23, 0);
                new HoleObsticle(23 + i, 25, 1);
                new HoleObsticle(23 + i, 24, 1);

            }
            #endregion

            new Door(25, 20, new BossLevel());

            #region Destroyable Obsticle
            EntitySpawner.currentLvlSecretDoor = new SecretDoor(17, 15, this);
			EntitySpawner.SecretDoorDestroyed = false;

			EntitySpawner.currentLvlBarrels = new Barrel[]{ // store newly created obsticles 
			    
			    new Barrel(7, 1),
                new Barrel(28, 5),
                new Barrel(27, 9),
                new Barrel(28, 9),
                new Barrel(28, 8),
                new Barrel(11, 18),
                new Barrel(16, 13),
                new Barrel(6, 14),
                new Barrel(3, 24),
                new Barrel(13, 25),
                new Barrel(13, 26),
                new Barrel(16, 28),
                new Barrel(17, 28),
                new Barrel(17, 27),
                new Barrel(22, 27),
                new Barrel(22, 28),
                new Barrel(23, 28)
            };
			#endregion

			#region Collumns
			new ColumnObsticle(10, 2);
            new ColumnObsticle(17, 2);
            new ColumnObsticle(22, 0);
            new ColumnObsticle(27, 0);
            new ColumnObsticle(21, 8);
            new ColumnObsticle(2, 7);
            new ColumnObsticle(11, 12);
            new ColumnObsticle(9, 21);
            new ColumnObsticle(10, 21);
            new ColumnObsticle(7, 25);
            new ColumnObsticle(23, 20);
            new ColumnObsticle(27, 20);
			#endregion

			#region Spikes
			for (int i = 0; i < 4; i++)
			{
				new Spike(7 + i, 15);
				new Spike(3, 17 + i);
				new Spike(4, 17 + i);

			}
			for (int i = 0; i < 3; i++)
			{
				new Spike(4, 4 + i);
				new Spike(5, 4 + i);
			}
			for (int i = 0; i < 2; i++)
			{
				new Spike(19 + i, 25);
				new Spike(19 + i, 24);
			}
			#endregion
		}
	}
}

