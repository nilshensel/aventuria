using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;
using Aventuria.GameLevels;
using Aventuria.GameEntities;
using System.Numerics;
using Aventuria.Engine.Methods;

namespace Aventuria.Enemies
{
    internal class GoblinSword : Enemy
    {
        public GoblinSword(float x, float y) : base()
        {

            X = x;
            Y = y;
            SetHitbox(32, 32, true);

            //Speed = 4;
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 60;
        }

        private int CDCounter = 0;

        public override void attack()
        {
            
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.ORANGE);
        }

        public override void OnLogic()
        {
            if (CDCounter == AttackCD) //to add: && if close enough to player
            {
                attack();
                CDCounter = 0;
            }
            else
            {
                Direction = Method.PointDirection(this.Position, EntitySpawner.player.Position);
                CDCounter++;
            }
        }

    }
}
