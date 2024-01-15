using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEye : Enemy
    {
        private int CDCounter;
        private bool active = false;
        int ShootDirection = 0;

		private double hoverVar;

        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 60;
            CDCounter = AttackCD;

            TextureManager.LoadMTexture("eye_sleep", @"Objects\enemies\eye\eye_sleep.png", new Vector2(0, 0), 2);
            TextureManager.LoadMTexture("eye_wake", @"Objects\enemies\eye\eye_wake.png", new Vector2(0, 0), 4);
            TextureManager.LoadMTexture("eye_open", @"Objects\enemies\eye\eye_open.png", new Vector2(0, 0), 1);

			hurtTexture = TextureManager.LoadMTexture("eye_hurt", @"Objects\enemies\eye\eye_hurt.png", new Vector2(0, 0), 2);
        }

        public override void OnLogic()
        {
            if (active)
            {
                Texture = TextureManager.Get("eye_open");

                if (CDCounter >= AttackCD)
                {
                    for(int i = 0; i <= 360; i+=45)
                    {
                        new ScryingEyeProjectile(X, Y, i);
                    }
                    
                    CDCounter = 0;
                }
                else
                {
                    CDCounter++;
                }
            }
            else
            {
                Texture = TextureManager.Get("eye_sleep");

                if (Method.PointDistance(this.Position, EntitySpawner.player.Position) <= 80)
                {
                    Texture = TextureManager.Get("eye_wake");
                    Hitbox.Set(16, 16);
                    active = true;
                }
            }
        }


		public override void OnDraw() {
			if (Texture == null) return;

			hoverVar = (hoverVar+0.1) % (Math.PI * 2);

            TextureManager.DrawMTextureExt(
                Texture,
                (int)TextureFrame,
                (int)X,
                (int)(Y + Math.Sin(hoverVar)*2),
                XScale,
                YScale,
				(float)DrawRotation,
                BlendColor
            );
		}
	}
}
