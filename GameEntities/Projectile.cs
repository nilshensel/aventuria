using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.GameEntities
{
    internal class Projectile : Entity
    {
        protected int lifeTimer = 600;
        public Projectile(float X, float Y, double Direction, double Speed)
        {
            Hitbox.Set(4, 4);

            // todo: fix x, y
            this.X = X;
            this.Y = Y;
            this.Direction = Direction;
            this.Speed = Speed;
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

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.WHITE);
        }
    }
}
