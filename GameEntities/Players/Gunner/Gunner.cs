using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
using Aventuria.GameEntities.Obsticle;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Players
{
	internal class Gunner : Player
	{
		public int ultProjDmg;
		public int bulletsPerShot;
		
		public Gunner(float X = 100, float Y = 100, int width = 8, int height = 10,
				  double movementSpeed = 2, int dashSpeed = 6, int dashDuration = 12, double projSpeed = 5,
				  int shotCooldown = 80, int dashCooldown = 120, int currentHP = 200, int maxHP = 300, int healAmount = 50,
				  int currentAmmo = 30, int maxAmmo = 30, int projDamage = 30, int ultCD = 500, 
				  int ultProjDmg = 300, int bulletsPerShot = 5)

			: base(X, Y, width, height, movementSpeed, dashSpeed, dashDuration, projSpeed, shotCooldown, dashCooldown, currentHP, maxHP, healAmount, currentAmmo, maxAmmo, projDamage, ultCD)
		{
			this.ultProjDmg = ultProjDmg;
			this.bulletsPerShot = bulletsPerShot;
			
			idleTexture = TextureManager.LoadMTexture("dwarf_idle", @"Objects\dwarf_idle.png", new Vector2(10, 10), 4);
			movingTexture = TextureManager.LoadMTexture("dwarf_move", @"Objects\dwarf_move.png", new Vector2(10, 10), 6);
			hurtTexture = TextureManager.LoadMTexture("dwarf_hurt", @"Objects\dwarf_hurt.png", new Vector2(10, 10), 2);
            Hitbox.Set(width, height, new Vector2(4, -1));
            wep = new GunnerWeapon();
			wep.Parent = this;
		}

		public void ShootProjectile() { wep.Shoot(); }
		

		public override void Dash()
		{
			if (Speed > 0 && dashDurationCounter == 0) // Dash into current direction. Only while already moving and dash not on CD.
			{
				SoundManager soundManager = new SoundManager("/Sounds/dash.wav");
				soundManager.PlaySound(0.1f);

				remainingDashCooldown = dashCooldown;
				dashing = true;
			}
		}

		public void Ultimate()
		{
			ultimateUp = false;
			remainingUltCooldown = ultCD;

			Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

			double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

			// todo recoil

			new GunnerUltBomb(X, Y, projectileDirection, 2, ultProjDmg);
		}

		public override void OnLogic()
		{
			if (Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);
			
			if (remainingDashCooldown > 0) remainingDashCooldown--;
			if (remainingUltCooldown > 0) remainingUltCooldown--;
			else ultimateUp = true;

			if (!dashing && Method.EntityCollisionPlace(this, Position, typeof(CollisionObsticle)) != null)
			{
				takeDamage(maxHP / 10); // take damage if player is stuck in a wall after a dash
			}

			if (healUp)
			{
				Heal();
			}


			//shooting
			if(Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT)) ShootProjectile();
			
			//ultimate
			if (ultimateUp && Raylib.IsKeyDown(KeyboardKey.KEY_F)) Ultimate();
			


			if (recharging)
			{
				Speed = 0;

				if (currentAmmo >= maxAmmo)
				{

                    recharging = false;
					currentAmmo = maxAmmo;
				}
				else
				{
					currentAmmo += 5;
				}
			}

			else if (dashing)
			{
				dashDurationCounter++;
				Speed = dashSpeed;

				// end dash on  end of duration or collision with wall
				if (dashDurationCounter >= dashDuration
				|| Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null
				|| Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null
				|| Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ScryingEyePillar)) != null
				|| Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(DestroyableObsticle)) != null)
				{
					// continue dash if it ends with the player in a hole obsticle
					dashing = false;
					Speed = 0;
					dashDurationCounter = 0;

					currentAmmo = maxAmmo;
					recharging = false;

					if (Method.EntityCollisionPlace(this, X, Y, typeof(HoleObsticle)) != null)
					{
						dashing = true;
						Speed = dashSpeed;
					}
				}
			}
			else
			{
				int moveDirectionX = (int)Raylib.IsKeyDown(KeyboardKey.KEY_D) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_A);
				int moveDirectionY = (int)Raylib.IsKeyDown(KeyboardKey.KEY_S) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_W);

				Vector2 moveDirection = new(moveDirectionX, moveDirectionY);
				double newDirection = Method.PointDirection(Vector2.Zero, moveDirection);

				if (moveDirection != Vector2.Zero)
				{
					Speed = movementSpeed;
					Direction = Method.PointDirection(Vector2.Zero, moveDirection);

					if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(CollisionObsticle)) != null)
					{
						if (moveDirectionX != 0 && Method.EntityCollisionPlace(this, X + moveDirectionX * (float)Speed, Y, typeof(CollisionObsticle)) == null)
						{ // only coliding on y-axis
							Direction = moveDirectionX == -1 ? 180 : 0; // change to horizontal direction
						}
						else if (moveDirectionY != 0 && Method.EntityCollisionPlace(this, X, Y + moveDirectionY * (float)Speed, typeof(CollisionObsticle)) == null) // only coliding on x-axis
						{
							Direction = moveDirectionY == -1 ? 90 : -90; // change to vertical direction
						}
						else
						{ // stop movement on collision
							Speed = 0;
							Direction = 0;
						}
					}
					else
					{
						Speed = movementSpeed;
						Direction = newDirection;

						if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_RIGHT) && remainingDashCooldown == 0)
						{
							Dash();
						}
						else if (Raylib.IsKeyDown(KeyboardKey.KEY_R) && currentAmmo < maxAmmo)
						{
							recharging = true;
						}
					}
				}
				else // player idle
				{
					Direction = 0;
					Speed = 0;

					if (Raylib.IsKeyDown(KeyboardKey.KEY_R) && currentAmmo < maxAmmo)
					{
                        SoundManager soundManager = new SoundManager("/Sounds/Reload.wav");
                        soundManager.PlaySound(0.1f);
                        recharging = true;
					}
				}
			}
            if (Raylib.IsKeyDown(KeyboardKey.KEY_C) && Raylib.IsKeyDown(KeyboardKey.KEY_H))
            {
                Cheats();
                wep.projectileDamage = int.MaxValue;
            }
        }
	}
}
