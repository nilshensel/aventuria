using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Players
{
    internal class Projectile : Entity
    {
        protected int lifeTimer = 200;
        public Projectile(float X, float Y, double Direction, double Speed)
        {
            Hitbox.Set(4, 4);

            Texture = TextureManager.Get("projectile_blue");
            SoundManager soundManager = new SoundManager("/Sounds/Player_Projectile.wav");
            soundManager.PlaySound(0.1f);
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

    }
}
