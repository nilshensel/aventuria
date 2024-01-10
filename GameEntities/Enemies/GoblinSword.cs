using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class GoblinSword : Enemy
    {

        private int CDCounter;
        public GoblinSword(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(24, 24);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 60;
            CDCounter = AttackCD;

            TextureManager.LoadMTexture("gobsword_idle", @"Objects\enemies\goblinsword\gobsword_idle.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("gobsword_run", @"Objects\enemies\goblinsword\gobsword_run.png", new Vector2(0, 0), 6);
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
                move(4, Method.PointDirection(Position, EntitySpawner.player.Position), 64);
                if (Speed == 0)
                {
                    Texture = TextureManager.Get("gobsword_idle");
                }
                else
                {
                    Texture = TextureManager.Get("gobsword_run");
                }
                CDCounter++;
            }
        }
    }
}
