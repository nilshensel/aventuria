using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class NecromancerAlly : Enemy
    {
        private int initialAttackCD;
        private int moveCD;

        public NecromancerAlly(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 120;
            initialAttackCD = AttackCD;
            moveCD = 30;
            TextureManager.LoadMTexture("necromancer_ally_move", @"Objects\enemies\necromancer\necromancer_ally_move.png", new Vector2(0, 0), 4);
            TextureManager.LoadMTexture("necromancer_ally_idle", @"Objects\enemies\necromancer\necromancer_ally_idle.png", new Vector2(0, 0), 4);
        }

        public override void OnLogic()
        {
            if(Speed == 0)
            {
                Texture = TextureManager.Get("necromancer_ally_idle");
            }
            else
            {
                Texture = TextureManager.Get("necromancer_ally_move");
            }

            if(moveCD <= 0)
            {
                if (!Program.layerList[Depth].Contains(EntitySpawner.necromancer))
                {
                    takeDamage(MaxHP);
                }

                if (AttackCD <= 0 && Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
                {
                    attack(20);
                    AttackCD = initialAttackCD;
                }
                else
                {
                    move(2, Method.PointDirection(Position, EntitySpawner.player.Position), EntitySpawner.necromancer);
                    AttackCD--;
                }
            }
            else
            {
                moveCD--;
            }
        }
    }
}
