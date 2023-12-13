using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEye : Enemy
    {
        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(48, 48);

            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 180;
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
            if (!active) //to add: && if close enough to player
            {
                active = true;
            }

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
