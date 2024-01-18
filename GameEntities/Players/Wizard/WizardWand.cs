using Aventuria.Engine.SoundManagement;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players {
	internal class WizardWand : Weapon {
		public WizardWand() {
			//visual
			Texture = TextureManager.LoadMTexture("wizardWand", @"Objects\wand.png", new Vector2(0, 3), 1);
			
			casingTexture = null;
			casingAmount = 0;

			weaponDistance = 8;

			kickback = 0;

			//sounds
			shotSound = new SoundManager("/Sounds/Player_Projectile.wav");
			shotSoundEmpty = new SoundManager("/Sounds/Player_Projectile_Empty.wav");

			maxCooldown = 30;

			ammoPerShot = 1;

			projectileType = typeof(WizardProj);

			projectileAmount = 1;
			projectileSpeed = 4;
			projectileDamage = 75;
		}
	}
}
