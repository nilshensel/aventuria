using Aventuria.Enemies;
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

        public static void spawnPlayer()
        {
            player = new Player();
            View.followEntity = player;
        }

        public static void spawnGoblinBomb()
        {
            goblinB = new GoblinBomb(0, 0);
        }

        public static void spawnGoblinSword()
        {
            goblinS = new GoblinSword(320, 320);
        }

        public static void spawnNecromacer()
        {
            necromancer = new Necromancer(0, 0);
        }

        public static void spawnScryingEye()
        {
            scryingEye = new ScryingEye(0, 0);
        }

        public static void spawnSkeletonWizard()
        {
            skeletonWizard = new SkeletonWizard(0, 0);
        }


        public static void randomPosition(Entity entity, string level)
        {
            if (level.Equals("Level1"))
            {
                // randomly selects room from level1 layout and then random coordinates within it
                int room = Raylib.GetRandomValue(1, 6);
                switch (room)
                {
                    case 1:
                        entity.X = Raylib.GetRandomValue(32, (224 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(32, (160 - (int)entity.Hitbox.Height));
                        break;

                    case 2:
                        entity.X = Raylib.GetRandomValue(608, (800 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(32, (352 - (int)entity.Hitbox.Height));
                        break;

                    case 3:
                        do // set new coordinates while spawning on holes
                        {
                            entity.X = Raylib.GetRandomValue(320, (448 - (int)entity.Hitbox.Width));
                            entity.Y = Raylib.GetRandomValue(32, (480 - (int)entity.Hitbox.Height));
                        }
                        while (entity.X >= (320 - (int)entity.Hitbox.Width) && entity.X <= 448 && entity.Y >= (320 - (int)entity.Hitbox.Height) && entity.Y <= 352);
                        break;

                    case 4:
                        do // set new coordinates while spawning on holes
                        {
                            entity.X = Raylib.GetRandomValue(32, (192 - (int)entity.Hitbox.Width));
                            entity.Y = Raylib.GetRandomValue(320, (480 - (int)entity.Hitbox.Height));
                        }
                        while ((entity.X <= 96 && entity.Y >= (384 - (int)entity.Hitbox.Height) && entity.Y <= 416) || (entity.X >= (96 - (int)entity.Hitbox.Width) && entity.X <= 128 && entity.Y >= (416 - (int)entity.Hitbox.Height) && entity.Y <= 448));
                        break;

                    case 5:
                        entity.X = Raylib.GetRandomValue(128, (640 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(608, (896 - (int)entity.Hitbox.Height));
                        break;

                    case 6:
                        entity.X = Raylib.GetRandomValue(544, (736 - (int)entity.Hitbox.Width));
                        entity.Y = Raylib.GetRandomValue(448, (576 - (int)entity.Hitbox.Height));
                        break;
                }
            }
        }
    }
}
