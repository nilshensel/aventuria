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
    internal class ScryingEye : Enemy
    {
        private int CDCounter;
        private bool active = false;

        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(24, 24);
            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 180;
            CDCounter = AttackCD;
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLUE);
        }

        public override void OnLogic()
        {
            if (!active && Method.PointDistance(this.Position, EntitySpawner.player.Position) <= 96)
            {
                active = true;
            }

            if (active && CDCounter >= AttackCD)
            {
                new ScryingEyeProjectile(X, Y);
                CDCounter = 0;
            }
            else
            {
                CDCounter++;
            }
        }

    }
}
