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
    internal class ScryingEye : Enemy
    {
        private int CDCounter;
        private bool active = false;

		private ManagedTexture eyeTexture;
		private double eyeFrame = 0;
		private double eyeFloatAnim = 0;

		private int eyeX { get => (int)X; }
		private int eyeY { get => (int)Y - 16 - (int)(3 * Math.Sin(eyeFloatAnim)); }
        public ScryingEye(float x, float y) : base()
        {
            X = x;
            Y = y;
            Hitbox.Set(24, 24);
            MaxHP = 250;
            CurrentHP = MaxHP;
            AttackCD = 180;
            CDCounter = AttackCD;

			TextureManager.LoadMTexture("eye_pillar", @"Objects\enemies\eye\eye_pillar.png", new Vector2(8, 8), 1);
			TextureManager.LoadMTexture("eye_sleep", @"Objects\enemies\eye\eye_sleep.png", new Vector2(8, 8), 2);
			TextureManager.LoadMTexture("eye_open", @"Objects\enemies\eye\eye_open.png", new Vector2(8, 8), 1);
            Texture = TextureManager.Get("eye_pillar");
			eyeTexture = TextureManager.Get("eye_sleep");

			TextureManager.LoadMTexture("projectile_red", @"Objects\projectiles\projectile_red.png", new Vector2(8, 8), 1);
        }

        public override void OnDraw()
        {
            DrawSelf();

			eyeFrame = (eyeFrame + 0.02) % eyeTexture.FrameCount;
			eyeFloatAnim = (eyeFloatAnim + 0.05) % Math.PI;

			TextureManager.DrawMTexture(eyeTexture, (int)eyeFrame, eyeX, eyeY);
        }

        public override void OnLogic()
        {
            if (!active && Method.PointDistance(this.Position, EntitySpawner.player.Position) <= 96)
            {
                active = true;
				eyeTexture = TextureManager.Get("eye_open");
            }

            if (active && CDCounter >= AttackCD)
            {
                new ScryingEyeProjectile(eyeX, eyeY);
                CDCounter = 0;
            }
            else
            {
                CDCounter++;
            }
        }

    }
}
