using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
    internal class ShotgunProjectile : Projectile
    {
        public ShotgunProjectile(float X, float Y, double Direction, double Speed) : base(X, Y, Direction, Speed)
        {
            //Hitbox.Set(6,6);
            lifeTimer = 300;
        }

        public override void OnLogic()
        {
            // destroy projectile on collision with a wall entity
            if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null
                || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null)
            {
                lifeTimer = 0;
            }

            if (lifeTimer > 0) lifeTimer--;
            else Destroy();
        }
    }
}
