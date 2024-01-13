using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Bar_Horizontal : Entity
    {
        string Type;
        int MarginTop;
        int MarginLeft;
        int Offset;
        ManagedTexture edge = TextureManager.LoadMTexture("bar_edge_h", @"Objects\UI\bar_edge_h.png", new Vector2(0, 0), 2);
        ManagedTexture color = TextureManager.LoadMTexture("bar_color_h", @"Objects\UI\bar_color_h.png", new Vector2(0, 0), 4);
        // 0: gray, 1: red, 2: yellow, 3: green, 4: purple

        public Bar_Horizontal(string type, int margintop, int marginleft) : base()
        {
            Type = type;
            MarginTop = margintop;
            MarginLeft = marginleft;
        }

        public override void OnGUI()
        {
            double maxhp = EntitySpawner.player.maxHP;
            double currenthp = EntitySpawner.player.currentHP;
            double maxammo = EntitySpawner.player.maxAmmo;
            double currentammo = EntitySpawner.player.currentAmmo;

            if (Type == "Health")
            {
                TextureManager.DrawMTexture(edge, 0, MarginLeft, MarginTop);
                TextureManager.DrawMTexture(edge, 1, MarginLeft + (int)maxhp + 4, MarginTop);
                fillHealthBar(currenthp, maxhp);
            }
            if (Type == "Ammo")
            {
                TextureManager.DrawMTexture(edge, 0, MarginLeft, MarginTop);
                TextureManager.DrawMTexture(edge, 1, MarginLeft + (int)maxammo + 4, MarginTop);
                fillAmmoBar(currentammo, maxammo);
            }
        }

        public void fillHealthBar(double current, double max)
        {
            for (int i = 0; i <= max; i++)
            {
                Offset = MarginLeft + i + 4;

                if (i < current)
                {
                    if (current > 0.5 * max) // hp bar 50% - 100%
                    {
                        TextureManager.DrawMTexture(color, 3, Offset, MarginTop);
                    }
                    else if (current < 0.25 * max) // hp bar 0% - 25%
                    {
                        TextureManager.DrawMTexture(color, 1, Offset, MarginTop);
                    }
                    else // hp bar 25% - 50%
                    {
                        TextureManager.DrawMTexture(color, 2, Offset, MarginTop);
                    }
                }
                else // hp bar empty
                {
                    TextureManager.DrawMTexture(color, 0, Offset, MarginTop);
                }
            }
        }

        public void fillAmmoBar(double current, double max)
        {
            for (int i = 0; i <= max; i++)
            {
                Offset = MarginLeft + i + 4;

                if (i < current)
                {
                    TextureManager.DrawMTexture(color, 4, Offset, MarginTop);
                }
                else
                {
                    TextureManager.DrawMTexture(color, 0, Offset, MarginTop);
                }
            }
        }
    }
}
