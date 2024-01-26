
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using Aventuria.Engine.SoundManagement;
using Raylib_cs;

namespace Aventuria.GameLevels
{
    public class Menu : Level
    {
        private SoundManager? soundManager;
        public override void OnStart()
        {
            new StartMenuScreen();
            new StartButton(-50, -50);
            new LoadButton(-50, 0);
            new ExitButton(-50, 50);
            soundManager = new SoundManager("/Sounds/Menu.wav");
            soundManager.PlaySound(0.1f);
        }
        public override void OnEnd()
        {
            if(soundManager != null)
            soundManager.StopSound();
        }
    }
}
