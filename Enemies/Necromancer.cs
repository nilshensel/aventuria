using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Enemies
{
    internal class Necromancer : Enemy
    {
        public Necromancer(float x, float y) : base()
        {
            this.X = x;
            this.Y = y;
            SetHitbox(64, 64, true);

            this.MaxHP = 500;
            this.CurrentHP = MaxHP;
            this.AttackCD = 120;
        }

        private int CDCounter = 0;

        public override void move()
        {

        }

        public override void attack()
        {
            
        }

        /* could have
        public void spawnAllies()
        {
            
        }
        */

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.RED);
        }

        public override void OnLogic()
        {
            //to add: if close enough to player
            if(CDCounter == AttackCD)
            {
                attack();
                CDCounter = 0;
            }
            else
            {
                move();
                CDCounter++;
            }
        }

    }
}
