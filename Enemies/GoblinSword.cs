using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class GobliinSword : Enemy
    {
        public GobliinSword() : base()
        {
            this.MaxHP = 200;
            this.CurrentHP = MaxHP;
            this.AttackCD = 60;

            this.X = 20;
            this.Y = 5;
            SetHitbox(20, 20, true);
        }

        private int CDCounter = 0;

        public override void move()
        {

        }

        public override void attack()
        {

        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLUE);
        }

        public override void OnLogic()
        {
            //to add: if close enough to player
            if (CDCounter == AttackCD)
            {
                attack();
                CDCounter = 0;
            }
            else
            {
                move();
                CDCounter++;
            }
        }

    }
}
