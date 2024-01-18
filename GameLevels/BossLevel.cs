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
            for (int i = 0; i < 5; i++)
            {
                EntitySpawner.spawnScryingEye(bosslevel);
            }
                soundManager = new SoundManager("/Sounds/BossLevel.mp3");
            soundManager.PlaySound(0.05f);
        }

        public override string ToString() => "BossLevel";
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}
