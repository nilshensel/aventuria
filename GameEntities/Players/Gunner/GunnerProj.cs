using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
    internal class GunnerProj : Projectile
    {
        

        public GunnerProj(float X, float Y, double Direction, double Speed, int projDmg) : base(X, Y, Direction, Speed, projDmg)
        {
			Hitbox.Set(2, 2);
            lifeTimer = 20;
        }

        public override void OnDraw() // todo: remove this and add texture
        {
            Hitbox.Draw();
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
