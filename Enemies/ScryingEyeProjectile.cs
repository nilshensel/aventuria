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
    internal class ScryingEyeProjectile : Entity
    {
        public ScryingEyeProjectile(float x, float y)
        {
            X = x;
            Y = y;
            SetHitbox(4, 4, false);

            Speed = 4;
            Direction = Method.PointDirection(this.Position, EntitySpawner.player.Position);
        }

        private int lifetime = 300;
        private int time = 0;

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLACK);
        }

        public override void OnLogic()
        {
            if(time < lifetime)
            {
                time++;
            }
            else
            {
                Destroy();
            }
        }

    }
}
