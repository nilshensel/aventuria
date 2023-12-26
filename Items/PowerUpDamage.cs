using Aventuria.Engine.Methods;
using Aventuria.GameEntities;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Items
{
    internal class PowerUpDamage : Items
    {
        public PowerUpDamage(int x, int y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("manaPotion", @"Objects\items\pickups\manaPotion.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("manaPotion");
        }

        public override void Effect()
        {
        //Projectile.
        }
    }
}
