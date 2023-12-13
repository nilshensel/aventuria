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
    internal class ScryingEyeProjectile : Entity
    {
        public ScryingEyeProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(4, 4);

            Speed = 4;
            Direction = Method.PointDirection(Position, EntitySpawner.player.Position);
        }

        private int lifetime = 300;
        private int time = 0;

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLACK);
        }

        public override void OnLogic()
        {
            if (time < lifetime)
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
