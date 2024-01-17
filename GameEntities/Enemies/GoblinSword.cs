using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class GoblinSword : Enemy
    {
        private int MoveCD = 0;
        private int DashDuration = 30;
        public GoblinSword(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(24, 24);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 180;

            TextureManager.LoadMTexture("gobsword_idle", @"Objects\enemies\goblinsword\gobsword_idle.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("gobsword_run", @"Objects\enemies\goblinsword\gobsword_run.png", new Vector2(0, 0), 6);

        }

        public override void OnLogic()
        {
            if (Speed == 0)
            {
                Texture = TextureManager.Get("gobsword_idle");
            }
            else
            {
                Texture = TextureManager.Get("gobsword_run");
            }

            if(MoveCD <= 0)
            {
                if(AttackCD <= 0)
                {
                    if (DashDuration > 0)
                    {
                        move(6, Method.PointDirection(Position, EntitySpawner.player.Position));
                        DashDuration--;
                    }
                    else
                    {
                        DashDuration = 6;
                        AttackCD = 120;
                        MoveCD = 60;
                    }

                    if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                    {
                        attack(20);
                        SoundManager soundManager = new SoundManager("/Sounds/stab_1.wav");
                        soundManager.PlaySound(0.05f);
                        DashDuration = 6;
                        DashDuration = 6;
                        AttackCD = 120;
                        MoveCD = 60;
                    }
                }
                else
                {
                    move(1, Method.PointDirection(Position, EntitySpawner.player.Position));
                    AttackCD--;
                }
            }
            else
            {
                Speed = 0;
                MoveCD--;
            }
        }
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            SoundManager soundManager = new SoundManager("/Sounds/Goblin_Damage.wav");
            soundManager.PlaySound(0.05f);
        }
    }
}
