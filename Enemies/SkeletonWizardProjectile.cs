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
            X = x;
            Y = y;
            SetHitbox(16, 16, true);

            Speed = 1;
            MaxHP = 50;
            CurrentHP = MaxHP;
            AttackCD = 120;
        }

        private int CDCounter = 0;

        public override void attack()
        {
            
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.GREEN);
        }

        public override void OnLogic()
        {
            if (CDCounter == AttackCD) //to add: if close enough to player
            {
                attack();
                CDCounter = 0;
            }
            else
            {
                Direction = 0; // to add: direction player
                CDCounter++;
            }

        }
    }
}
