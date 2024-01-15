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
            Speed = 1;
            MaxHP = 50;
            CurrentHP = MaxHP;

            TextureManager.LoadMTexture("evilSkeletonGuy_skull", @"Objects\enemies\skeletonguy\evilSkeletonGuy_skull.png");
            Texture = TextureManager.Get("evilSkeletonGuy_skull");
        }

        public override void OnLogic()
        {
            if (!Program.layerList[Depth].Contains(EntitySpawner.skeletonWizard))
            {
                takeDamage(MaxHP);
            }

            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(20);
                takeDamage(MaxHP);
            }
            else
            {
                if(Method.EntityCollisionPlace(this, Position, EntitySpawner.skeletonWizard))
                {
                    Speed = 1;
                    Direction = Method.PointDirection(Position, EntitySpawner.player.Position);
                }
                else
                {
                    move(1, Method.PointDirection(Position, EntitySpawner.player.Position));
                }
            }
        }
    }
}
