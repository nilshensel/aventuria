using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class GobliinBomb : Enemy
    {
        public GobliinBomb(float x, float y) : base()
        {
            this.X = x;
            this.Y = y;
            SetHitbox(32, 32, true);

            this.MaxHP = 150;
            this.CurrentHP = MaxHP;
            this.AttackCD = 60;
        }

        public override void move()
        {
        }

        public override void attack()
        {
            //...
            Destroy();
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.YELLOW);
        }

        public override void OnLogic()
        {
            /*
            if (close enough to player)
            {
                attack();
            }
            else
            {
                move();
            }
            */
        }

    }
}
