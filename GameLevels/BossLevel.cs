using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities;
using Aventuria.GameLevels.Layout;
using Aventuria.Methods;
using Aventuria.GameEntities.Enemies;

namespace Aventuria.GameLevels
{
    internal class BossLevel : Level
    {
        SoundManager? soundManager;
        public override void OnStart()
        {
            BossLevelLayout bosslevel = new BossLevelLayout();
            EntitySpawner.player.PlacePlayer(16 * 15, 16 * 3);
            EntitySpawner.spawnNecromacer(bosslevel, 160, 400);
            EntitySpawner.spawnScryingEye(bosslevel, 20, 18);
            EntitySpawner.spawnScryingEye(bosslevel, 9, 18);
            EntitySpawner.spawnScryingEye(bosslevel, 25, 10);
            EntitySpawner.spawnScryingEye(bosslevel, 2, 10);
            soundManager = new SoundManager("/Sounds/BossLevel.mp3");
            soundManager.PlaySound(0.05f);

			// for save/load
			EntitySpawner.currentlvlEnemies = Entity.GetAll(typeof(Enemy));
			EntitySpawner.SecretDoorDestroyed = false;
		}

        public override string ToString() => "BossLevel";
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}
