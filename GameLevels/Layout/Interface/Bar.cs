using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Bar : Entity
    {
        string Type;
        int MarginTop;
        int MarginLeft;
        int OffsetTop;
        int OffsetLeft;

        ManagedTexture background;
        ManagedTexture green;
        ManagedTexture yellow;
        ManagedTexture red;
        ManagedTexture purple;

        public Bar(string type, int margintop, int marginleft) : base()
        {
            Type = type;
            MarginTop = margintop;
            MarginLeft = marginleft;
            OffsetTop = MarginTop + 3;
            background = TextureManager.LoadMTexture("bar_background", @"Objects\BarTiles\bar_background.png");
            green = TextureManager.LoadMTexture("healthbar_green", @"Objects\BarTiles\bar_green.png");
            yellow = TextureManager.LoadMTexture("healthbar_yellow", @"Objects\BarTiles\bar_yellow.png");
            red = TextureManager.LoadMTexture("healthbar_red", @"Objects\BarTiles\bar_red.png");
            purple = TextureManager.LoadMTexture("ammobar_purple", @"Objects\BarTiles\bar_purple.png");
        }

        public override void OnGUI()
        {
            TextureManager.DrawMTexture(background, 0, MarginLeft, MarginTop);

            if (Type == "Health")
            {
                fillHealthBar();
            }
            else if (Type == "Ammo")
            {
                fillAmmoBar();
            }
        }

        public void fillHealthBar()
        {
            double maxhp = EntitySpawner.player.maxHP;
            double currenthp = EntitySpawner.player.currentHP;

            for (int i = 0; i <= 50; i++)
            {
                OffsetLeft = MarginLeft + i * 4 + 4;

                if (i * 4 < currenthp)
                {
                    if (currenthp > 0.5 * maxhp) // hp bar 50% - 100%
                    {
                        TextureManager.DrawMTexture(green, 0, OffsetLeft, OffsetTop);
                    }
                    else if (currenthp < 0.25 * maxhp) // hp bar 0% - 25%
                    {
                        TextureManager.DrawMTexture(red, 0, OffsetLeft, OffsetTop);
                    }
                    else // hp bar 25% - 50%
                    {
                        TextureManager.DrawMTexture(yellow, 0, OffsetLeft, OffsetTop);
                    }
                }
            }
        }

        public void fillAmmoBar()
        {
            double ammo = EntitySpawner.player.currentAmmo;

            for (int i = 0; i <= 50; i++)
            {
                OffsetLeft = MarginLeft + i * 4 + 4;

                if (i * 4 < ammo)
                {
                    TextureManager.DrawMTexture(purple, 0, OffsetLeft, OffsetTop);
                }
            }
        }
    }
}
