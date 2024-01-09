using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.GameLevels.Layout;
using Aventuria.Methods;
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
            player = new Player(0, 0);
            randomPosition(player);
            //View.followEntity = player;
        }

        public static void spawnGoblinBomb()
        {
            goblinB = new GoblinBomb(0, 0);
            randomPosition(goblinB);
        }

        public static void spawnGoblinSword()
        {
            goblinS = new GoblinSword(0, 0);
            randomPosition(goblinS);
        }

        public static void spawnNecromacer()
        {
            necromancer = new Necromancer(0, 0);
            randomPosition(necromancer);
        }

        public static void spawnScryingEye()
        {
            scryingEye = new ScryingEye(0, 0);
            randomPosition(scryingEye);
            new ScryingEyePillar(scryingEye.X, scryingEye.Y);
        }

        public static void spawnSkeletonWizard()
        {
            skeletonWizard = new SkeletonWizard(0, 0);
            randomPosition(skeletonWizard);
        }


        public static void randomPosition(Entity entity)
        {
            LevelBuilder layout = new Level1Layout();
            int row;
            int column;


            if (Helpers.Helpers.IsType(ref Defaults.DefaultLevel, typeof(Level1)))
            {
                layout = new Level1Layout();
            }

            if (Helpers.Helpers.IsType(ref Defaults.DefaultLevel, typeof(Level2)))
            {
                layout = new Level2Layout();
            }

            if (Helpers.Helpers.IsType(ref Defaults.DefaultLevel, typeof(BossLevel)))
            {
                layout = new BossLevelLayout();
            }

            do
            {
                row = Raylib.GetRandomValue(0, layout.Rows);
                column = Raylib.GetRandomValue(0, layout.Columns);
                entity.X = 16 * row;
                entity.Y = 16 * column;
            }
            while (layout.textureMap[column, row] < 5 || layout.textureMap[column, row] > 9
                || Method.EntityCollisionPlace(entity, entity.X, entity.Y, typeof(CollisionObsticle)) != null);



        }
    }
}
