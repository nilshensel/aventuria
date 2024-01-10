using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Healthbar : Entity
    {
        int margintop = -24;
        int marginleft = 0;
        HealthbarTile[] healthbar = new HealthbarTile[51];
        HealthbarTile healthbarleft;
        HealthbarTile healthbarright;

        public Healthbar() : base()
        {
            TextureManager.LoadMTexture("healthbar_left", @"Objects\HealthbarTiles\healthbar_left.png");
            TextureManager.LoadMTexture("healthbar_right", @"Objects\HealthbarTiles\healthbar_right.png");
            TextureManager.LoadMTexture("healthbar_green", @"Objects\HealthbarTiles\healthbar_green.png");
            TextureManager.LoadMTexture("healthbar_yellow", @"Objects\HealthbarTiles\healthbar_yellow.png");
            TextureManager.LoadMTexture("healthbar_red", @"Objects\HealthbarTiles\healthbar_red.png");
            TextureManager.LoadMTexture("healthbar_gray", @"Objects\HealthbarTiles\healthbar_gray.png");

            healthbarleft = new HealthbarTile(marginleft, margintop);
            healthbarleft.Texture = TextureManager.Get("healthbar_left");

            marginleft += 4;

            for (int i = 0; i <= 50; i++)
            {
                healthbar[i] = new HealthbarTile(marginleft + i * 4, margintop);
                healthbar[i].Texture = TextureManager.Get("healthbar_gray");
            }

            healthbarright = new HealthbarTile(marginleft + 202, margintop);
            healthbarright.Texture = TextureManager.Get("healthbar_right");
        }

        public override void OnLogic()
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
                    healthbar[i].Texture = TextureManager.Get("healthbar_gray");
                }
            }
        }
    }
}
