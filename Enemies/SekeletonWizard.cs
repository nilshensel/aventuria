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
        public SkeletonWizard(float x, float y) : base()
        {
            this.X = x;
            this.Y = y;
            SetHitbox(48, 48, true);

            this.MaxHP = 150;
            this.CurrentHP = MaxHP;
            this.AttackCD = 300;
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
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.GREEN);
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
