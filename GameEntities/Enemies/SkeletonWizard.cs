using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class SkeletonWizard : Enemy
    {
        private int CDCounter;
        SkeletonWizardProjectile projectile;

        public SkeletonWizard(float x, float y) : base()
        {
            X = x;
            Y = y;

            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 120;
            CDCounter = AttackCD;

			Hitbox.Set(17, 22, new Vector2(9, 22));

            TextureManager.LoadMTexture("evilSkeletonGuy_idle", @"Objects\enemies\skeletonguy\evilSkeletonGuy_idle.png", new Vector2(13, 24), 4);
            TextureManager.LoadMTexture("evilSkeletonGuy_move", @"Objects\enemies\skeletonguy\evilSkeletonGuy_move.png", new Vector2(13, 24), 2);
			hurtTexture = TextureManager.LoadMTexture("evilSkeletonGuy_hurt", @"Objects\enemies\skeletonguy\evilSkeletonGuy_hurt.png", new Vector2(13, 24), 2);
        }

        public override void OnLogic()
        {
            if (CDCounter >= AttackCD && !Program.layerList[Depth].Contains(projectile))
            {
                projectile = new SkeletonWizardProjectile(X, Y);
                CDCounter = 0;
            }
            else
            {
                move(3, -Method.PointDirection(Position, EntitySpawner.player.Position));
                if (Speed == 0)
                {
                    Texture = TextureManager.Get("evilSkeletonGuy_idle");
                }
                else
                {
                    Texture = TextureManager.Get("evilSkeletonGuy_move");
                }
                CDCounter++;
            }
        }

    }
}
