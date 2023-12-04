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
    internal class GoblinBomb : Enemy
    {
        public GoblinBomb(float x, float y) : base()
        {
            X = x;
            Y = y;
            SetHitbox(32, 32, true);

            //Speed = 4;
            MaxHP = 150;
            CurrentHP = MaxHP;
        }

        public override void attack()
        {
            //...
            Destroy();
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.YELLOW);
        }

        public override void OnLogic()
        {
            
            if (false) //condition: if close enough to player
            {
                attack();
            }
            else
            {
                Direction = Method.PointDirection(this.Position, EntitySpawner.player.Position);
            }
        }

    }
}
