using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Bar : Entity
    {
        string Type;
        int MarginTop;
        int MarginLeft;
        BarTile[] healthbar = new BarTile[51];
        BarTile healthbarleft;
        BarTile healthbarright;

        public Bar(string type, int margintop, int marginleft) : base()
        {
            Type = type;
            MarginTop = margintop;
            MarginLeft = marginleft;

            TextureManager.LoadMTexture("bar_left", @"Objects\BarTiles\bar_left.png");
            TextureManager.LoadMTexture("bar_right", @"Objects\BarTiles\bar_right.png");
            TextureManager.LoadMTexture("bar_gray", @"Objects\BarTiles\bar_gray.png");
            TextureManager.LoadMTexture("healthbar_green", @"Objects\BarTiles\bar_green.png");
            TextureManager.LoadMTexture("healthbar_yellow", @"Objects\BarTiles\bar_yellow.png");
            TextureManager.LoadMTexture("healthbar_red", @"Objects\BarTiles\bar_red.png");
            TextureManager.LoadMTexture("ammobar_purple", @"Objects\BarTiles\bar_purple.png");

            healthbarleft = new BarTile(marginleft, margintop);
            healthbarleft.Texture = TextureManager.Get("bar_left");

            marginleft += 4;

            for (int i = 0; i <= 50; i++)
            {
                healthbar[i] = new BarTile(marginleft + i * 4, margintop);
                healthbar[i].Texture = TextureManager.Get("bar_gray");
            }

            healthbarright = new BarTile(marginleft + 202, margintop);
            healthbarright.Texture = TextureManager.Get("bar_right");
        }

        public override void OnGUI()
        {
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
                if (i * 4 < currenthp)
                {
                    if (currenthp > 0.5 * maxhp) // hp bar 50% - 100%
                    {
                        healthbar[i].Texture = TextureManager.Get("healthbar_green");
                    }
                    else if (currenthp < 0.25 * maxhp) // hp bar 0% - 25%
                    {
                        healthbar[i].Texture = TextureManager.Get("healthbar_red");
                    }
                    else // hp bar 25% - 50%
                    {
                        healthbar[i].Texture = TextureManager.Get("healthbar_yellow");
                    }
                }
                else
                {
                    healthbar[i].Texture = TextureManager.Get("bar_gray");
                }
            }
        }

        public void fillAmmoBar()
        {
            double ammo = EntitySpawner.player.currentAmmo;

            for (int i = 0; i <= 50; i++)
            {
                if (i * 4 < ammo)
                {
                    healthbar[i].Texture = TextureManager.Get("ammobar_purple");
                }
                else
                {
                    healthbar[i].Texture = TextureManager.Get("bar_gray");
                }
            }
        }
    }
}
