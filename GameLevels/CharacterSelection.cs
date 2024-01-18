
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
            new GunnerButton(-60, -60);
            new WizardButton(-200, -60);
            new MeeleButton(80, -60);
            soundManager = new SoundManager("/Sounds/CharacterSelection.wav");
            soundManager.PlaySound(0.08f);
        }
        public override void OnEnd()
        {
            if (soundManager != null)
                soundManager.StopSound();
        }
    }
}
