using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Raylib_cs;

namespace Aventuria.GameEntities.Enemies
{
    internal class GoblinSword : Enemy
    {

        private int CDCounter;
        public GoblinSword(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 60;
            CDCounter = AttackCD;


        }

        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.ORANGE);
        }

        public override void OnLogic()
        {
            if (CDCounter >= AttackCD && Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(20);
                CDCounter = 0;
            }
            else
            {
                move(4, Method.PointDirection(Position, EntitySpawner.player.Position));
                CDCounter++;
            }
        }
    }
}
