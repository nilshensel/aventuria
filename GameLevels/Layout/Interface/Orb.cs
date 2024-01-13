using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Orb : Entity
    {
        int MarginTop;
        int MarginLeft;
        int Offset;
        ManagedTexture texture = TextureManager.LoadMTexture("ult_orb", @"Objects\UI\ult_orb.png", new Vector2(0, 0), 2);

        public Orb(int marginbottom, int marginright)
        {
            MarginTop = marginbottom;
            MarginLeft = marginright;

        }

        public override void OnGUI()
        {
            int maxcooldown = EntitySpawner.player.ultCD;
            int currentcooldown = EntitySpawner.player.remainingUltCooldown;

            TextureManager.DrawMTexture(texture, 1, MarginLeft, MarginTop);
            fillUltOrb(currentcooldown, maxcooldown);
        }

        public void fillUltOrb(int current, int max)
        {
            int Offset = (int)(texture.Height * (double)current / max);
            TextureManager.DrawMTexturePart(texture, 0, MarginLeft, MarginTop + Offset, 0, Offset, texture.Width, texture.Height);
        }
    }
}
