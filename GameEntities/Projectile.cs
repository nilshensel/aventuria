using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.GameEntities
{
    internal class Projectile : Entity
    {
        int lifeTimer = 600;
        public Projectile(float X, float Y, double Direction, double Speed)
        {
            Hitbox.Set(6, 6);

            // todo: fix x, y
            this.X = X;
            this.Y = Y;
            this.Direction = Direction;
            this.Speed = Speed;
        }

        public override void OnLogic()
        {
            // destroy projectile on collision with a wall entity
            if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null)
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
