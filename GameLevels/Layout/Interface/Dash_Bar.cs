using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Dash_Bar : Entity
    {
        private int MarginTop;
        private int MarginLeft;
        private int Offset;
        private UIButton button;
        private ManagedTexture texture = TextureManager.LoadMTexture("dash_bar", @"Objects\UI\dash_bar.png", new Vector2(0, 0), 2);

        public Dash_Bar(int marginright, int marginbottom)
        {
            MarginTop = Defaults.WindowHeight - (texture.Height + marginbottom);
            MarginLeft = Defaults.WindowWidth - (texture.Width + marginright);
            button = new UIButton(')', MarginLeft + texture.Width - 16, MarginTop + texture.Height - 10);
        }

        public override void OnGUI()
        {
            int maxcooldown = EntitySpawner.player.dashCooldown;
            int currentcooldown = EntitySpawner.player.remainingDashCooldown;

            TextureManager.DrawMTexture(texture, 1, MarginLeft, MarginTop);
            fillDashBar(currentcooldown, maxcooldown);

            if(currentcooldown == 0)
            {
                button.Toggle(true);
            }
            else
            {
                button.Toggle(false);
            }
        }

        public void fillDashBar(int current, int max)
        {
            int Offset = (int)(texture.Height * (double)current / max);
            TextureManager.DrawMTexturePart(texture, 0, MarginLeft, MarginTop + Offset, 0, Offset, texture.Width, texture.Height);
        }
    }
}
