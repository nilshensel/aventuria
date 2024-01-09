using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEyeProjectile : Entity
    {
        private int lifetime = 300;
        private int time = 0;

        public ScryingEyeProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(4, 4);

            Speed = 4;
            Direction = Method.PointDirection(Position, EntitySpawner.player.Position);
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.BLACK);
        }

        public override void OnLogic()
        {
            if (time < lifetime)
            {
                if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    EntitySpawner.player.takeDamage(20);
                    Destroy();
                }
                if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Obsticle.Wall)) != null)
                {
                    Destroy();
                }
                time++;
            }
            else
            {
                Destroy();
            }
        }

    }
}
