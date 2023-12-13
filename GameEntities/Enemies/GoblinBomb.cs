using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.GameEntities.Enemies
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

            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(40);
                Destroy();
            }
            else
            {
                move(4, Method.PointDirection(Position, EntitySpawner.player.Position));
            }
        }

    }
}
