using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
	internal class GunnerUltBomb : Projectile
	{
		static Random Random = new Random();
		double initialDirection;

		int count = 9;
		double onHitDirection;

		public GunnerUltBomb(float X, float Y, double Direction, double Speed, int projDmg) : base(X, Y, Direction, Speed, projDmg)
		{
			SoundManager soundManager = new SoundManager("/Sounds/Gunner_Ult.wav");
			soundManager.PlaySound(0.05f);
			Hitbox.Set(8, 8);
			initialDirection = Direction;

			onHitDirection = 360 / count;

			Texture = TextureManager.LoadMTexture("GunnerUlt", @"Objects\projectiles\projectile_red.png", new Vector2(4, 4), 1);
		}

		public override void OnLogic()
		{
			Direction = initialDirection + Random.Next(-40, 40);

			base.OnLogic();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();

			View.SetScreenshake(10, 30);

			for (int i = 0; i < count; i++)
			{
				SoundManager soundManager = new SoundManager("/Sounds/Gunner_Ult.wav");
				soundManager.PlaySound(0.02f);
				new GunnerProj(X, Y, onHitDirection * i, 5, 100);
			}
		}
	}
}
