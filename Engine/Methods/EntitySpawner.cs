using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Raylib_cs;

namespace Aventuria.Engine.Methods
{
    internal static class EntitySpawner
    {

        public static Player player;
        public static GoblinBomb goblinB;
        public static GoblinSword goblinS;
        public static Necromancer necromancer;
        public static ScryingEye scryingEye;
        public static SkeletonWizard skeletonWizard;

	    public static void spawnWall(float x, float y, int width, int height)
	    {
	      new Wall(x, y, width, height);
	    }

	    public static void spawnPlayer(string level, float x, float y)
        {
            player = new Player(x, y);
            View.followEntity = player;
        }

        public static void spawnGoblinBomb(string level)
        {
            goblinB = new GoblinBomb(0, 0);
            randomPosition(goblinB, level);
        }

        public static void spawnGoblinSword(string level)
        {
            goblinS = new GoblinSword(0, 0);
            randomPosition(goblinS, level);
        }

        public static void spawnNecromacer(string level)
        {
            necromancer = new Necromancer(0, 0);
            randomPosition(necromancer, level);
        }

        public static void spawnScryingEye(string level)
        {
            scryingEye = new ScryingEye(0, 0);
            randomPosition(scryingEye, level);
        }

        public static void spawnSkeletonWizard(string level)
        {
            skeletonWizard = new SkeletonWizard(0, 0);
            randomPosition(skeletonWizard, level);
        }


        public static void randomPosition(Entity entity, string level)
        {
            if (level.Equals("Level1"))
            {
                // randomly selects room from level1 layout and then random coordinates within it
                int room = Raylib.GetRandomValue(1, 5);
                switch (room)
                {
                    //case :
                    //    entity.X = Raylib.GetRandomValue(16, (112 - (int)entity.Hitbox.Width));
                    //    entity.Y = Raylib.GetRandomValue(16, (80 - (int)entity.Hitbox.Height));
                    //    break;

                    case 1:
                        entity.X = Raylib.GetRandomValue(304, (400 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(16, (176 - (int)entity.Hitbox.Height));
                        break;

                    case 2:
                        do // set new coordinates while spawning on holes
                        {
                            entity.X = Raylib.GetRandomValue(80, (224 - (int)entity.Hitbox.Width));
                            entity.Y = Raylib.GetRandomValue(8, (240 - (int)entity.Hitbox.Height));
                        }
                        while (entity.X >= (160 - (int)entity.Hitbox.Width) && entity.X <= 224 && entity.Y >= (160 - (int)entity.Hitbox.Height) && entity.Y <= 176);
                        break;

                    case 3:
                        do // set new coordinates while spawning on holes
                        {
                            entity.X = Raylib.GetRandomValue(32, (96 - (int)entity.Hitbox.Width));
                            entity.Y = Raylib.GetRandomValue(320, (240 - (int)entity.Hitbox.Height));
                        }
                        while ((entity.X <= 96 && entity.Y >= (192 - (int)entity.Hitbox.Height) && entity.Y <= 208) || (entity.X >= (48 - (int)entity.Hitbox.Width) && entity.X <= 64 && entity.Y >= (208 - (int)entity.Hitbox.Height) && entity.Y <= 224));
                        break;

                    case 4:
                        entity.X = Raylib.GetRandomValue(64, (320 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(204, (448 - (int)entity.Hitbox.Height));
                        break;

                    case 5:
                        entity.X = Raylib.GetRandomValue(272, (368 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(224, (288 - (int)entity.Hitbox.Height));
                        break;
                }
            }
        }
    }
}
