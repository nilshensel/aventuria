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
		private enum eState {
			sleep,
			wake,
			active
		}

		private eState state = eState.sleep;

        private int initialAttackCD;
        private bool active = false;

		private double spriteOffset = 0;
		private double hoverVar = 0;

        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 60;
            initialAttackCD = AttackCD;

            TextureManager.LoadMTexture("eye_sleep", @"Objects\enemies\eye\eye_sleep.png", new Vector2(8, 8), 4);
            TextureManager.LoadMTexture("eye_wake", @"Objects\enemies\eye\eye_wake.png", new Vector2(8, 8), 4);
			TextureManager.LoadMTexture("eye_open", @"Objects\enemies\eye\eye_open.png", new Vector2(8, 8), 1);

			//it doesn't move, but just in case
			idleTexture = TextureManager.Get("eye_sleep");
			movingTexture = idleTexture;

			hurtTexture = TextureManager.LoadMTexture("eye_hurt", @"Objects\enemies\eye\eye_hurt.png", new Vector2(8, 8), 2);

			Texture = TextureManager.Get("eye_sleep");

			TextureSpeed = 0.025f;

			Hitbox.Set(14, 14, new Vector2(7,7));
			Hitbox.Enabled = false;
        }

		public override void OnLogic()
        {
			switch(state) {
				case eState.sleep:
					if (Method.PointDistance(this.Position, EntitySpawner.player.Position) <= 80) {
						idleTexture = TextureManager.Get("eye_wake");
						TextureFrame = 0;
						TextureSpeed = 0.075f;
						state = eState.wake;
					}
				break;

				case eState.wake:
					if(TextureFrame >= Texture.FrameCount-1) {
						idleTexture = TextureManager.Get("eye_open");;
						Hitbox.Enabled = true;
						state = eState.active;
					}
				break;

				case eState.active:
					if(AttackCD > 0) AttackCD--;
					else {
						for(int i = 0; i <= 360; i+=45) {
							new ScryingEyeProjectile(X, Y, i);
						}

						AttackCD = initialAttackCD;
					}
				break;
			}
        }
        public override void takeDamage(double amount)
        {
            base.takeDamage(amount);
            SoundManager soundManager = new SoundManager("/Sounds/Scrying_Eye_Damage.wav");
            soundManager.PlaySound(0.03f);
        }


		public override void OnDraw() {
			if(Texture == null) return;

			hoverVar = (hoverVar + TextureSpeed) % (Math.PI * 2);
			spriteOffset = Math.Sin(hoverVar) * 2;
		
			TextureManager.DrawMTexture(
				Texture, 
				(int)TextureFrame, 
				(int)X, 
				(int)(Y + spriteOffset)
			);
		}
	}
}
