using Aventuria.Engine.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Items
{
    internal class Key : Items
    {
        public Key(int x, int y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
            TextureManager.LoadMTexture("key", @"Objects\items\pickups\key.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("key");


        }

        public override void Effect()
        {
            EntitySpawner.player.hasKey = true;
        }
    }
}
