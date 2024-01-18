using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameEntities.Players;
using Aventuria.GameLevels.Layout.Interface;
using Aventuria.Methods;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.Engine.Methods
{
    internal static class EntitySpawner
    {
        public static Inventory Inventory;
        public static Player player;
        public static GoblinBomb goblinB;
        public static GoblinSword goblinS;
        public static Necromancer necromancer;
        public static ScryingEye scryingEye;
        public static SkeletonWizard skeletonWizard;
        public static int Characternr;

        // stored values for save/load
        public static DestroyableObsticle[]? currentLevelDestroyableObsticles;
        public static Chest currentLevelChest;
        public static SavePoint currentSavePoint;
        
        private static int cellWidth = 16;


        public static void spawnPlayer()
        {
            switch (Characternr)
            {
                case (0):
                    player = new Wizard(32, 32);
                    break;
                case (1):
                    player = new Gunner(32, 32);
                    break;
                case (2):
                    player = new Melee(32, 32);
                    break;
                default:
                    break;
            }
        }

        public static void spawnGoblinBomb(LevelBuilder level, int x = 0, int y = 0, bool random = true)
        {
            goblinB = new GoblinBomb(x, y);
            if (random)
            {
                randomPosition(goblinB, level);
            }
        }

        public static void spawnGoblinSword(LevelBuilder level, int x = 0, int y = 0, bool random = true)
        {
            goblinS = new GoblinSword(x, y);
            if (random)
            {
                randomPosition(goblinS, level);
            }
        }

        public static void spawnNecromacer(LevelBuilder level, int x = 0, int y = 0, bool random = true)
        {
            necromancer = new Necromancer(160, 400);
        }

        public static void spawnScryingEye(LevelBuilder level, int x = 0, int y = 0, bool random = true)
        {
            ScryingEyePillar pillar = new ScryingEyePillar(x, y);
            scryingEye = new ScryingEye(x, y);

            float prevHitboxHeight = pillar.Hitbox.Height;
            Vector2 prevHitboxOffset = pillar.Hitbox.Offset;

            if (random)
            {
                pillar.Hitbox.Set(pillar.Hitbox.Width, pillar.Hitbox.Height + 6, new Vector2(0, 10));
                randomPosition(pillar, level);
                pillar.Hitbox.Set(pillar.Hitbox.Width, prevHitboxHeight, prevHitboxOffset);
            }

            scryingEye.Position = pillar.Position - new Vector2(0, 6);
        }

        public static void spawnSkeletonWizard(LevelBuilder level, int x = 0, int y = 0, bool random = true)
        {
            skeletonWizard = new SkeletonWizard(x, y);
            if (random)
            {
                randomPosition(skeletonWizard, level);
            }
        }


        public static void randomPosition(Entity entity, LevelBuilder level)
        {
            LevelBuilder layout = level;
            int row;
            int column;

            do
            {
                row = Raylib.GetRandomValue(1, layout.Rows - 1);
                column = Raylib.GetRandomValue(1, layout.Columns - 1);
                entity.X = 16 * row + cellWidth / 2;
                entity.Y = 16 * column + cellWidth / 2;
            }
            while (layout.textureMap[column, row] < 5 || layout.textureMap[column, row] > 9
                || Method.EntityCollisionPlace(entity, entity.X, entity.Y, typeof(CollisionObsticle)) != null
                || Method.EntityCollisionPlace(entity, entity.X, entity.Y, typeof(Enemy)) != null
                || Method.PointDistance(entity.Position, player.Position) < 80);
        }
    }
}
