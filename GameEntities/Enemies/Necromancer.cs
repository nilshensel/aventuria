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
    internal class Necromancer : Enemy
    {
        public Necromancer(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(64, 64);

            Speed = 2;
            MaxHP = 500;
            CurrentHP = MaxHP;
            AttackCD = 120;
        }

        private int CDCounter = 0;

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.RED);
        }

        public override void OnLogic()
        {
            if (CDCounter >= AttackCD && Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(40);
                CDCounter = 0;
            }
            else
            {
                move(2, Method.PointDirection(Position, EntitySpawner.player.Position));
                CDCounter++;
            }
        }

    }
}
