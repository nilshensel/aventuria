using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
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
            Hitbox.Set(24, 24);
            MaxHP = 150;
            CurrentHP = MaxHP;
            AttackCD = 120;
            CDCounter = AttackCD;

            idleTexture = TextureManager.LoadMTexture("evilSkeletonGuy_idle", @"Objects\enemies\skeletonguy\evilSkeletonGuy_idle.png", new Vector2(13, 12), 4);
            movingTexture = TextureManager.LoadMTexture("evilSkeletonGuy_move", @"Objects\enemies\skeletonguy\evilSkeletonGuy_move.png", new Vector2(15, 12), 2);
			hurtTexture = TextureManager.LoadMTexture("evilSkeletonGuy_hurt", @"Objects\enemies\skeletonguy\evilSkeletonGuy_hurt.png", new Vector2(13, 12), 2);

			Hitbox.Set(16, 22, new Vector2(8, 11));
		}

        public override void OnLogic()
        {
            if (CDCounter >= AttackCD && !Program.layerList[Depth].Contains(projectile))
            {
                projectile = new SkeletonWizardProjectile(X, Y - 12, this);
                CDCounter = 0;
            }
            else
            {
                move(3, -Method.PointDirection(Position, EntitySpawner.player.Position));
                CDCounter++;
            }
        }
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            if (amount > 0)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Skeleton_Wizard_Damage.wav");
                soundManager.PlaySound(0.05f);
            }
        }
    }
}
