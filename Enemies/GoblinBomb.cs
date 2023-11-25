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
        public GobliinBomb() : base()
        {
            this.MaxHP = 200;
            this.CurrentHP = MaxHP;
            this.AttackCD = 60;

            this.X = 20;
            this.Y = 5;
            SetHitbox(20, 20, true);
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
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLUE);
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
