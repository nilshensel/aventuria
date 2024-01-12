using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;
using Aventuria.Engine.Methods;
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
            Hitbox.Set(24, 24);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 300;
            CDCounter = AttackCD;
            TextureManager.LoadMTexture("evilSkeletonGuy_idle", @"Objects\enemies\skeletonguy\evilSkeletonGuy_idle.png", new Vector2(20, 20), 4);
            TextureManager.LoadMTexture("evilSkeletonGuy_move", @"Objects\enemies\skeletonguy\evilSkeletonGuy_move.png", new Vector2(20, 20), 2);

			//propare projectile
			TextureManager.LoadMTexture("projectile_green", @"Objects\projectiles\projectile_green.png", new Vector2(8, 8), 1);
        }

        public override void OnLogic()
        {
            if (CDCounter == AttackCD && projectile == null)
            {
                projectile = new SkeletonWizardProjectile(X, Y);
                CDCounter = 0;
            }
            else
            {
                move(3, -Method.PointDirection(Position, EntitySpawner.player.Position));
                if(Speed == 0)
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
