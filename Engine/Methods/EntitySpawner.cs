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
        public static int Characternr;

        // stored values for save/load
        public static SecretDoor currentLvlSecretDoor;
        public static bool SecretDoorDestroyed;
        public static Barrel[]? currentLvlBarrels;
        public static Chest currentLevelChest;
        public static List<Entity> currentlvlEnemies;

        private static int cellWidth = 16;


        public static void spawnPlayer(float x = 32, float y = 32)
        {
            switch (Characternr)
            {
                case (0):
                    player = new Wizard(x, y);
                    break;
                case (1):
                    player = new Gunner(x, y);
                    break;
                case (2):
                    player = new Melee(x, y);
                    break;
                default:
                    break;
            }
        }

        public static void spawnGoblinBomb(LevelBuilder level, float x = 0, float y = 0)
        {
            GoblinBomb goblinB = new GoblinBomb(x, y);
            if (x == 0 && y == 0)
            {
                randomPosition(goblinB, level);
            }
        }

        public static void spawnGoblinSword(LevelBuilder level, float x = 0, float y = 0)
        {
            GoblinSword goblinS = new GoblinSword(x, y);
            if (x == 0 && y == 0)
            {
                randomPosition(goblinS, level);
            }
        }

        public static void spawnNecromacer(LevelBuilder level, float x = 0, float y = 0)
        {
            Necromancer necromancer = new Necromancer(x, y);
            if (x == 0 && y == 0)
            {
                randomPosition(necromancer, level);
            }
        }

        public static void spawnScryingEye(LevelBuilder level, float x = 0, float y = 0)
        {
            ScryingEyePillar pillar = new ScryingEyePillar(x * 16 + 8, y * 16 + 8);
            ScryingEye scryingEye = new ScryingEye(x * 16 + 8, y * 16 + 8);

            if (x == 0 && y == 0)
            {
                float prevHitboxHeight = pillar.Hitbox.Height;
                Vector2 prevHitboxOffset = pillar.Hitbox.Offset;
                pillar.Hitbox.Set(pillar.Hitbox.Width, pillar.Hitbox.Height + 6, new Vector2(0, 10));
                randomPosition(pillar, level);
                pillar.Hitbox.Set(pillar.Hitbox.Width, prevHitboxHeight, prevHitboxOffset);
            }

            scryingEye.Position = pillar.Position - new Vector2(0, 6);
        }

        public static void spawnSkeletonWizard(LevelBuilder level, float x = 0, float y = 0)
        {
            SkeletonWizard skeletonWizard = new SkeletonWizard(x, y);
            if (x == 0 && y == 0)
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
