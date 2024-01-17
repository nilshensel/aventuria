using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEye : Enemy
    {
        private int initialAttackCD;
        private bool active = false;

        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 60;
            initialAttackCD = AttackCD;

            TextureManager.LoadMTexture("eye_sleep", @"Objects\enemies\eye\eye_sleep.png", new Vector2(8, 8), 2);
            TextureManager.LoadMTexture("eye_wake", @"Objects\enemies\eye\eye_wake.png", new Vector2(8, 8), 4);
            TextureManager.LoadMTexture("eye_open", @"Objects\enemies\eye\eye_open.png", new Vector2(8, 8), 1);

			Hitbox.Set(14, 14, new Vector2(7,7));
			Hitbox.Enabled = false;
        }

        public override void OnLogic()
        {
            if (active)
            {
                Texture = TextureManager.Get("eye_open");

                if (AttackCD <= 0)
                {
                    for(int i = 0; i <= 360; i+=45)
                    {
                        new ScryingEyeProjectile(X, Y, i);
                    }
                    AttackCD = initialAttackCD;
                }
                else
                {
                    AttackCD--;
                }
            }
            else
            {
                Texture = TextureManager.Get("eye_sleep");

                if (Method.PointDistance(this.Position, EntitySpawner.player.Position) <= 80)
                {
                    Texture = TextureManager.Get("eye_wake");
                    Hitbox.Enabled = true;
                    active = true;
                }
            }
        }
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            SoundManager soundManager = new SoundManager("/Sounds/Scrying_Eye_Damage.wav");
            soundManager.PlaySound(0.03f);
        }

    }
}
