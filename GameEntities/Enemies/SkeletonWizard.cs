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

            TextureManager.LoadMTexture("evilSkeletonGuy_idle", @"Objects\enemies\skeletonguy\evilSkeletonGuy_idle.png", new Vector2(0, 0), 4);
            TextureManager.LoadMTexture("evilSkeletonGuy_move", @"Objects\enemies\skeletonguy\evilSkeletonGuy_move.png", new Vector2(2, 0), 2);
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
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            SoundManager soundManager = new SoundManager("/Sounds/Skeleton_Wizard_Damage.wav");
            soundManager.PlaySound(0.05f);
        }
    }
}
