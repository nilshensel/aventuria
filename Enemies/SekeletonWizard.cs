using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;
using Aventuria.Engine.Methods;

namespace Aventuria.Enemies
{
    internal class SkeletonWizard : Enemy
    {
        public SkeletonWizard(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(48, 48);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 300;
        }

        private int CDCounter = 0;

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
                Speed = 3;
                Direction = -(Method.PointDirection(this.Position, EntitySpawner.player.Position));
                CDCounter++;
            }
        }

    }
}
