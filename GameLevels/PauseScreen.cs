
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using Aventuria.Engine.SoundManagement;
using Raylib_cs;
using Aventuria.Engine.Methods;

namespace Aventuria.GameLevels
{
    public class PauseScreen : Level
    {
        private SoundManager? soundManager;
        public override void OnStart()
        {
            View.followEntity = null;
            View.SetTargetPosition(0, 0, true);

            new Background();
            new ContinueButton(-50, -50);
            new LoadButton(-50, 0);
            new ExitButton(-50, 50);

            soundManager = new SoundManager("/Sounds/Menu.wav");
            soundManager.PlaySound(0.1f);
        }
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}
