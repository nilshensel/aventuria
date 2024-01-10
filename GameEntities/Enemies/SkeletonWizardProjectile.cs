using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizardProjectile : Enemy
    {
        private int CDCounter;

        public SkeletonWizardProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            Speed = 1;
            MaxHP = 50;
            CurrentHP = MaxHP;
            AttackCD = 120;
            CDCounter = AttackCD;

            TextureManager.LoadMTexture("wizard_projectile", @"Objects\projectiles\projectile_green.png", new Vector2(0, 0), 1);
            Texture = TextureManager.Get("wizard_projectile");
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
                move(1, Method.PointDirection(Position, EntitySpawner.player.Position), 800);
                CDCounter++;
            }

        }
    }
}
