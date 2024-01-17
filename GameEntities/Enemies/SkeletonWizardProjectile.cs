using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizardProjectile : Enemy
    {
        public SkeletonWizardProjectile(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(16, 16);
            MaxHP = 50;
            CurrentHP = MaxHP;

            Texture = TextureManager.LoadMTexture("evilSkeletonGuy_skull", @"Objects\projectiles\skeletonWizardProjectile.png", new Vector2(8,8), 3);
			
			Hitbox.Set(10, 10, new Vector2(5,5));
		}

        public override void OnLogic()
        {
            if (!Program.layerList[Depth].Contains(EntitySpawner.skeletonWizard))
            {
                takeDamage(MaxHP);
            }
            else if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(20);
                takeDamage(MaxHP);
            }
            else
            {
                move(1, Method.PointDirection(Position, EntitySpawner.player.Position), EntitySpawner.skeletonWizard);
            }
        }
    }
}
