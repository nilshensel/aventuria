using Aventuria.Engine.Methods;
using Aventuria.GameLevels.Layout.Buttons_and_Backgrounds;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Ult_Orb : Entity
    {
        private int MarginTop;
        private int MarginLeft;
        private int Offset;
        private UIButton button;
        private ManagedTexture texture = TextureManager.LoadMTexture("ult_orb", @"Objects\UI\ult_orb.png", new Vector2(0, 0), 2);

        public Ult_Orb(int marginright, int marginbottom)
        {
            MarginTop = Defaults.WindowHeight - (texture.Height + marginbottom);
            MarginLeft = Defaults.WindowWidth - (texture.Width + marginright);
            button = new UIButton('f', MarginLeft + (texture.Width / 2) - 8, MarginTop + texture.Height -12);
        }

        public override void OnGUI()
        {
            int maxcooldown = EntitySpawner.player.ultCD;
            int currentcooldown = EntitySpawner.player.remainingUltCooldown;

            TextureManager.DrawMTexture(texture, 1, MarginLeft, MarginTop);
            fillUltOrb(currentcooldown, maxcooldown);

            if (currentcooldown == 0)
            {
                button.Toggle(true);
            }
            else
            {
                button.Toggle(false);
            }
        }

        public void fillUltOrb(int current, int max)
        {
            int Offset = (int)(texture.Height * (double)current / max);
            TextureManager.DrawMTexturePart(texture, 0, MarginLeft, MarginTop + Offset, 0, Offset, texture.Width, texture.Height);
        }
    }
}
