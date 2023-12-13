using Aventuria.Engine.Methods;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Items
{
    internal class HealthPack : Items
    {
        private Items item;
        public HealthPack(int x, int y) : base(x, y)
        {
            this.X = x;
            this.Y = y;
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, 32, 32, Color.YELLOW);
        }
        public override void Effect()
        {
            EntitySpawner.player.HealUp = true;
        }
    }
}
