using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameLevels.Layout;
using Aventuria.Items;
using Aventuria.Methods;

namespace Aventuria.GameLevels
{
    public class Level2 : Level
    {
        private SoundManager? soundManager;
        public override void OnStart()
        {
            Level2Layout level2 = new Level2Layout();
            EntitySpawner.player.PlacePlayer(16 * 14, 16 * 16);
            for (int i = 0; i < 4; i++)
            {
                EntitySpawner.spawnSkeletonWizard(level2);
                EntitySpawner.spawnGoblinBomb(level2);
                EntitySpawner.spawnGoblinSword(level2);
            }
            EntitySpawner.spawnScryingEye(level2, 5, 25);
            EntitySpawner.spawnScryingEye(level2, 5, 2);
            EntitySpawner.spawnScryingEye(level2, 24, 2);
            EntitySpawner.spawnScryingEye(level2, 16, 25);
            EntitySpawner.spawnScryingEye(level2, 25, 27);

            EntitySpawner.player.hasKey = false;
            soundManager = new SoundManager("/Sounds/Game.ogg");
            soundManager.PlaySound(0.1f);

			// for save/load
			EntitySpawner.currentlvlEnemies = Entity.GetAll(typeof(Enemy));
		}
        public override string ToString() => "Level2";
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}
