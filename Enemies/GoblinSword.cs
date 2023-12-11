using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.GameEntities;
using Raylib_cs;

namespace Aventuria.Enemies
{
    internal class GoblinSword : Enemy
    {

        private int CDCounter;
        public GoblinSword(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(32, 32);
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
            if (CDCounter >= AttackCD && Method.EntityCollisionPlace(this, this.Position, EntitySpawner.player))
            {
                attack(20);
                CDCounter = 0;
            }
            else
            {
                if(Method.EntityCollisionPlace(this, this.Position, typeof(GameEntities.Walls)) == null)
                {
                    Speed = 4;
                    Direction = Method.PointDirection(this.Position, EntitySpawner.player.Position);
                }
                else
                {
                    Speed = 0;
                    Direction = 0;
                }
                CDCounter++;
            }
        }
    }
}
