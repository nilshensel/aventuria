using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Bar_Horizontal : Entity
    {
        private string Type;
        private int MarginTop;
        private int MarginLeft;
        private int Offset;
        private UIButton rButton;
        private ManagedTexture icons = TextureManager.LoadMTexture("icons", @"Objects\UI\icons.png", new Vector2(0, 0), 3);
        private ManagedTexture edge = TextureManager.LoadMTexture("bar_edge", @"Objects\UI\bar_edge.png", new Vector2(0, 0), 2);
        private ManagedTexture color = TextureManager.LoadMTexture("bar_color", @"Objects\UI\bar_color.png", new Vector2(0, 0), 4);
        // 0: gray, 1: red, 2: yellow, 3: green, 4: purple

        public Bar_Horizontal(string type, int marginleft, int margintop)
        {
            Type = type;
            MarginTop = margintop;
            MarginLeft = marginleft;
            if (Type == "Ammo")
            {
                rButton = new UIButton('r', -16, MarginTop);
            }
        }

        public override void OnGUI()
        {
            int maxhp = EntitySpawner.player.maxHP;
            int currenthp = EntitySpawner.player.currentHP;
            int maxammo = EntitySpawner.player.maxAmmo;
            int currentammo = EntitySpawner.player.currentAmmo;

            if (Type == "Health")
            {
                TextureManager.DrawMTexture(icons, 0, MarginLeft, MarginTop);
                TextureManager.DrawMTexture(edge, 0, MarginLeft + 20, MarginTop);
                TextureManager.DrawMTexture(edge, 1, MarginLeft + maxhp + 24, MarginTop);
                fillHealthBar(currenthp, maxhp);
            }
            if (Type == "Ammo")
            {
                TextureManager.DrawMTexture(icons, 1, MarginLeft, MarginTop);
                TextureManager.DrawMTexture(edge, 0, MarginLeft + 20, MarginTop);
                TextureManager.DrawMTexture(edge, 1, MarginLeft + maxammo + 24, MarginTop);
                rButton.SetPositon(MarginLeft + EntitySpawner.player.maxAmmo + 32, MarginTop);
                fillAmmoBar(currentammo, maxammo);
            }
        }

        public void fillHealthBar(int current, int max)
        {
            for (int i = 0; i <= max; i++)
            {
                Offset = MarginLeft + i + 24;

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

        public void fillAmmoBar(int current, int max)
        {
            for (int i = 0; i <= max; i++)
            {
                Offset = MarginLeft + i + 24;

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
