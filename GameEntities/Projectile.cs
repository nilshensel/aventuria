using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities
{
    internal class Projectile : Entity
    {
        protected int lifeTimer = 300;
        public Projectile(float X, float Y, double Direction, double Speed)
        {
            this.X = X;
            this.Y = Y;
            this.Direction = Direction;
            this.Speed = Speed;

            Hitbox.Set(8, 8, new(4, 4));

            Texture = TextureManager.Get("projectile_blue");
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

        //public override void EndDraw()
        //{
        //    Hitbox.Draw();
        //}
    }
}
