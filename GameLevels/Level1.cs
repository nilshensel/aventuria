using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aventuria.Methods;
using Aventuria.GameEntities.Enemies;
using Aventuria.Engine.Methods;
using Aventuria.Items;
using Aventuria.GameLevels.Layout;
using Aventuria.Engine.SoundManagement;
using Raylib_cs;

namespace Aventuria.GameLevels
{
    internal class Level1 : Level
    {
        private SoundManager? soundManager;

        public override void OnStart()
        {
			Level1Layout level1 = new Level1Layout();
            EntitySpawner.spawnPlayer();
            for (int i = 0; i < 4; i++)
            {
                EntitySpawner.spawnSkeletonWizard(level1);
                EntitySpawner.spawnScryingEye(level1);
                EntitySpawner.spawnGoblinBomb(level1);
                EntitySpawner.spawnGoblinSword(level1);
            }
            soundManager = new SoundManager("/Sounds/Game.ogg");
            soundManager.PlaySound(0.1f);
        }
    
        public override string ToString() => "Level1";

        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}

