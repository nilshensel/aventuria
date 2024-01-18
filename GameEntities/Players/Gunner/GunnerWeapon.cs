using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Aventuria.GameEntities;
using Aventuria.Engine.SoundManagement;

namespace Aventuria.GameEntities.Players {
	internal class GunnerWeapon : Weapon {
		public GunnerWeapon() {
			//visual
			Texture = TextureManager.LoadMTexture("gunnerWeapon", @"Objects\dwarf_shotgun.png", new Vector2(0, 4), 1);
			
			casingTexture = TextureManager.LoadMTexture("gunnerShell", @"Objects\FX\gunnerShell.png", new Vector2(8, 8), 1);
			casingAmount = 2;

			smokeTexture = TextureManager.LoadMTexture("gunnerSmoke", @"Objects\FX\weaponSmoke.png", new Vector2(8, 8), 3);

			//sounds
			shotSound = new SoundManager("/Sounds/Gunner_Projectile.wav");

			maxCooldown = 100;

			ammoPerShot = 6;

			projectileAmount = 6;
			projectileSpeed = 4;
			projectileDamage = 100;	//only one projectile hits at a time anyway
			projectileSpread = 5;
		}
	}
}
