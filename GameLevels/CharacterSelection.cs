
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using Aventuria.Engine.SoundManagement;
using Raylib_cs;

namespace Aventuria.GameLevels
{
    public class CharacterSelection : Level
    {
        private SoundManager? soundManager;
        public override void OnStart()
        {
            new Background();
            new GunnerButton(-60, -90);
            new WizardButton(-200, -90);
            new MeeleButton(80, -90);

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
