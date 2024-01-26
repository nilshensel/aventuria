using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;
using Aventuria.TextureManagement;
using Aventuria.Engine.SoundManagement;

namespace Aventuria.GameEntities.Players {
	internal class Weapon : Entity {
		
		private Player? parent = null; //the player that is currently holding the weapon	
		public Player? Parent { 
			get => parent;
			set {
				parent = value;

				if(value != null) {
					IsPersistent = value.IsPersistent;
				}

				else {
					IsPersistent = false;
				}
			}
		}

		#region visual
			protected ManagedTexture? casingTexture;	//the texture of the casing particle
			protected int casingAmount = 0;				//the amount of casings the gun will create when shooting

			protected double weaponDistance = 7; //how far the gun will be drawn away from the parent
			protected int kickback = 20;	//how much the gun will rotate when shooting
		
			protected ManagedTexture? smokeTexture; //the texture of the smoke that will appear at the end of the barrel while on cooldown
		#endregion

		#region sounds
			protected SoundManager? shotSound;	//the sound that plas when the weapon is shot
			protected SoundManager? shotSoundEmpty = new SoundManager("/Sounds/Gunner_Projectile_Empty.wav");	//the sound that plays when the weapon is shot but the parent is out of ammo
			protected SoundManager? reloadSound; //the sound that plays when the weapon's cooldown reaches 0
		#endregion

		protected double currentDistance { get => weaponDistance - 4 * cooldownAmount; }	//how far the gun will be drawn away from the parent

		protected double barrelX { get => X + Method.LengthDirectionX(Texture.Width, Direction); }	//X position of the end of the weapon
		protected double barrelY { get => Y + Method.LengthDirectionY(Texture.Width, Direction); }	//Y position of the end of the weapon


		protected int cooldown = 0;	//the current cooldown
		protected int maxCooldown = 20;	//the cooldown that is set to when the weapon is shot
		public double cooldownAmount { get => (double)cooldown / maxCooldown; }

		protected int ammoPerShot = 1;	//how much ammo it costs to shoot the weapon

		protected Type projectileType = typeof(GunnerProj);	//the type of the projectile the weapon will shoot
		protected int projectileAmount = 1;	//how many projectiles the weapon shoots
		protected int projectileSpeed = 4;	//how fast the projectiles move
		public int projectileDamage = 50;	//how much damage a projectile will deal
		protected int projectileSpread = 0;	//


		public void Shoot() {
			if(cooldown > 0) return; //abort if weapon is on cooldown
			if(Parent == null) return; //abort if parent is null
			if(Parent.recharging) return; //abort if parent is recharging


			//if not enough ammo, click and return
			if(Parent.currentAmmo < ammoPerShot) {
				cooldown = 20;
				if(shotSoundEmpty != null) shotSoundEmpty.PlaySound(0.03f);
				return;
			}
			//otherwise remove ammo
			else Parent.currentAmmo -= ammoPerShot;

			//play sound
			if(shotSoundEmpty != null && Parent.currentAmmo < ammoPerShot) shotSoundEmpty.PlaySound(0.04f);
			if(shotSound != null) shotSound.PlaySound(0.03f);

			//spawn projectiles
			int amount = projectileAmount / 2;
			for (int i = -amount; i <= amount; i++) {

				Activator.CreateInstance(projectileType, new object [] {
					(float)X,	//using the base position so player can shoot things that are too close
					(float)Y, 
					Direction + i * projectileSpread,
					projectileSpeed, 
					projectileDamage
				});
			}


			//drop casings
			if(casingTexture != null) {
				for(int i=0; i<casingAmount; i++) {
					FXParticle particle = new FXParticle(
						X,
						Y,
						casingTexture,
						0,
						Direction - 180 + Program.GameRandom.Next(-45,45),
						2
					);

					particle.DrawRotation = Program.GameRandom.Next(360);
					particle.Depth = Depth+1;

					particle.Friction = 0.05;
					particle.BounceOffSolid = true;

					particle.LifeTimer = (int)Math.Floor(Defaults.TargetFPS * 2.5);
				}
			}


			//set cooldown
			cooldown = maxCooldown;
		}


		public override void OnLogic() {
			if(cooldown > 0) {
				if(reloadSound != null && cooldown-1 <= 0) reloadSound.PlaySound(0.03f);
				cooldown--;
			}
		}

		public override void EndLogic() {
			if(Parent == null) return;
			if(!Parent.IsAlive) {
				parent = null;
				return;
			}

			if(Depth != Parent.Depth) Depth = Parent.Depth;
			
			Direction = Method.PointDirection(Parent.Position, Method.GetMouseWorldPosition()); 

			X = (int)(Parent.X + Method.LengthDirectionX(currentDistance, Direction));
			Y = (int)(Parent.Y + Method.LengthDirectionY(currentDistance, Direction));

			DrawRotation = Direction + (kickback * cooldownAmount * YScale);
			YScale = Parent.XScale;
		}

		public override void OnDraw() {}
		public override void EndDraw() {
			//smoke particles
			if(smokeTexture != null) {
				if(cooldown > 0 && cooldown % Math.Min(15, maxCooldown) == 0) {
					FXParticle projectile = new FXParticle(
						(int)barrelX,
						(int)barrelY,
						smokeTexture,
						0.025f,
						90,
						0.25
					);
				}
			}

			base.OnDraw();
		}
	}
}
