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
            new Level1Layout();
            EntitySpawner.spawnPlayer(30 ,30);
            //EntitySpawner.spawnGoblinBomb(60, 180);
            EntitySpawner.spawnGoblinSword(60, 200);
            EntitySpawner.spawnSkeletonWizard(90, 350);
            soundManager = new SoundManager("/Sounds/Game.ogg");
            Raylib.SetSoundVolume(soundManager.loadSound, 0.02f);
            soundManager.PlaySound();
        }
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
		public override string ToString() => "Level1";
    }
}

