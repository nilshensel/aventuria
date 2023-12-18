using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;
using Aventuria.Engine.Methods;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizard : Enemy
    {
        private int CDCounter;
        SkeletonWizardProjectile projectile;

        public SkeletonWizard(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(24, 24);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 300;
            CDCounter = AttackCD;
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.GREEN);
        }

        public override void OnLogic()
        {
            if (CDCounter == AttackCD && projectile == null)
            {
                projectile = new SkeletonWizardProjectile(X, Y);
                CDCounter = 0;
            }
            else
            {
                move(3, -Method.PointDirection(Position, EntitySpawner.player.Position));
                CDCounter++;
            }
        }

    }
}
