using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.Enemies
{
    internal class GoblinBomb : Enemy
    {
        public GoblinBomb(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(32, 32);
            MaxHP = 150;
            CurrentHP = MaxHP;
        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.YELLOW);
        }

        public override void OnLogic()
        {

            if (Method.EntityCollisionPlace(this, this.Position, EntitySpawner.player))
            {
                attack(40);
                Destroy();
            }
            else
            {
                Speed = 4;
                Direction = Method.PointDirection(this.Position, EntitySpawner.player.Position);
            }
        }

    }
}
