using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class GoblinBomb : Enemy
    {
        public GoblinBomb(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(24, 24);
            MaxHP = 150;
            CurrentHP = MaxHP;

            TextureManager.LoadMTexture("gobbomb_idle", @"Objects\enemies\goblinbomb\gobbomb_idle.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("gobbomb_run", @"Objects\enemies\goblinbomb\gobbomb_run.png", new Vector2(0, 0), 6);

        }

        public override void OnLogic()
        {

            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(40);
                takeDamage(MaxHP);
            }
            else
            {
                move(4, Method.PointDirection(Position, EntitySpawner.player.Position));
                if (Speed == 0)
                {
                    Texture = TextureManager.Get("gobbomb_idle");
                }
                else
                {
                    Texture = TextureManager.Get("gobbomb_run");
                }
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
