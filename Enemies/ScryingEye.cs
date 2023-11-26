using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class ScryingEye : Enemy
    {
        public ScryingEye(float x, float y) : base()
        {
            this.X = x;
            this.Y = y;
            SetHitbox(48, 48, true);

            this.MaxHP = 250;
            this.CurrentHP = MaxHP;
            this.AttackCD = 180;
        }

        private int CDCounter = 0;
        private bool active = false;

        public override void attack()
        {
            ScryingEyeProjectile projectile = new ScryingEyeProjectile(X, Y);
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLUE);
        }

        public override void OnLogic()
        {
            /* 
            if(!active && //player is close enough)
            {
                active  = true;
            } 
            */

            if (active && CDCounter == AttackCD)
            {
                attack();
                CDCounter = 0;
            }
            else
            {
                CDCounter++;
            }
        }

    }
}
