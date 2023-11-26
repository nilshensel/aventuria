using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;
using System.Diagnostics.Metrics;

namespace Aventuria.Enemies
{
    internal class SkeletonWizardProjectile : Enemy
    {
        public SkeletonWizardProjectile(float x, float y)
        {
            this.X = x;
            this.Y = y;
            SetHitbox(16, 16, true);

            this.MaxHP = 50;
            this.CurrentHP = MaxHP;
            this.AttackCD = 120;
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
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.GREEN);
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
