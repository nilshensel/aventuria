using Aventuria.Engine.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;

namespace Aventuria.GameLevels
{
    public class Menu : Level
    {
        private SoundManager? soundManager;
        public override void OnStart()
        {
            new Background();
            new StartButton(0, -50);
            new LoadButton(0, 0);
            new ExitButton(0, 50);
            soundManager = new SoundManager("/Sounds/Menu.mp3");
            Raylib.SetSoundVolume(soundManager.loadSound, 0.01f);

            soundManager.PlaySound();
        }
        public override void OnEnd()
        {
            if(soundManager != null)
            soundManager.StopSound();
        }
    }
}
