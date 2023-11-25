using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class SkeletonWizard : Enemy
    {
        public SkeletonWizard() : base()
        {
            this.MaxHP = 200;
            this.CurrentHP = MaxHP;
            this.AttackCD = 60;

            this.X = 15;
            this.Y = 5;
            SetHitbox(20, 20, true);
        }

        private int CDCounter = 0;

        public override void move()
        {

        }

        public override void attack()
        {
            SkeletonWizardProjectile projectile = new SkeletonWizardProjectile(X, Y);
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLUE);
        }

        public override void OnLogic()
        {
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
