using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class Necromancer : Enemy
    {
        private int ultCD;
        private int initialUltCD;
        private int initialAttackCD;

        public Necromancer(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            MaxHP = 1000;
            CurrentHP = MaxHP;
            AttackCD = 120;
            initialAttackCD = AttackCD;
            ultCD = 300;
            initialUltCD = ultCD;

            idleTexture = TextureManager.LoadMTexture("necromancer_idle", @"Objects\enemies\necromancer\necromancer_idle.png", new Vector2(8, 11), 4);
            movingTexture = TextureManager.LoadMTexture("necromancer_move", @"Objects\enemies\necromancer\necromancer_move.png", new Vector2(8, 11), 4);
        
			Hitbox.Set(12, 16, new Vector2(6, 8));
		}

        public override void OnLogic()
        {
            if (Speed == 0)
            {
                Texture = TextureManager.Get("necromancer_idle");
            }
            else
            {
                Texture = TextureManager.Get("necromancer_move");
            }

            if (ultCD <= 0)
            {
                for(int i = 0; i < 6; i++)
                {
                    new NecromancerAlly(X, Y, this);
                }
                ultCD = initialUltCD;
            }
            else if (AttackCD <= 0)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Player_Projectile.wav");
                soundManager.PlaySound(0.05f);
                new NecromancerProjectile(X, Y, Method.PointDirection(Position, EntitySpawner.player.Position), this);
                AttackCD = initialAttackCD;
            }
            else
            {
                move(1, Method.PointDirection(Position, EntitySpawner.player.Position));
                AttackCD--;
                ultCD--;
            }
        }
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            if (amount > 0)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Necromancer_Damage.wav");
                soundManager.PlaySound(0.05f);
            }
        }
    }
}
