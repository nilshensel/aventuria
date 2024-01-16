using Aventuria.Engine.Methods;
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
            Hitbox.Set(42, 56);
            MaxHP = 1000;
            CurrentHP = MaxHP;
            AttackCD = 120;
            initialAttackCD = AttackCD;
            ultCD = 900;
            initialUltCD = ultCD;
            TextureManager.LoadMTexture("necromancer_idle", @"Objects\enemies\necromancer\necromancer_idle.png", new Vector2(0, 0), 4);
            TextureManager.LoadMTexture("necromancer_move", @"Objects\enemies\necromancer\necromancer_move.png", new Vector2(0, 0), 4);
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
                new NecromancerAlly(X, Y);
                new NecromancerAlly(X + 16, Y);
                new NecromancerAlly(X + 16, Y - 16);
                new NecromancerAlly(X - 16, Y + 16);
                new NecromancerAlly(X - 16, Y);
                new NecromancerAlly(X - 16, Y - 16);
                ultCD = initialUltCD;
            }
            else if (AttackCD <= 0)
            {
                new NecromancerProjectile(X, Y, Method.PointDirection(Position, EntitySpawner.player.Position));
                AttackCD = initialAttackCD;
            }
            else
            {
                move(1, Method.PointDirection(Position, EntitySpawner.player.Position));
                AttackCD--;
                ultCD--;
            }
        }
    }
}
