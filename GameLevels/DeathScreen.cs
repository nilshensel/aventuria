using Aventuria.Engine.SoundManagement;
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels
{
    internal class DeathScreen : Level
    {
        private SoundManager? soundManager;
        public override void OnStart()
        {
            View.followEntity = null;
            View.SetTargetPosition(0, 0, true);
            new Background();
            new Text(-160, -60, 0);
            new RestartButton(-50, 0);
            new ExitButton(-50, 50);
            soundManager = new SoundManager("/Sounds/lose.wav");
            soundManager.PlaySound(0.1f);
        }
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}
