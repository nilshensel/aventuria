using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;
using System.Diagnostics.Metrics;
using Aventuria.Engine.Methods;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizardProjectile : Enemy
    {
        private int CDCounter;

        public SkeletonWizardProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(8, 8);
            Speed = 1;
            MaxHP = 50;
            CurrentHP = MaxHP;
            AttackCD = 120;
            CDCounter = AttackCD;
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.GREEN);
        }

        public override void OnLogic()
        {
            if (CDCounter >= AttackCD && Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(20);
                CDCounter = 0;
            }
            else
            {
                move(1, Method.PointDirection(Position, EntitySpawner.player.Position));
                CDCounter++;
            }

        }
    }
}
