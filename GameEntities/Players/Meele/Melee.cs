using Aventuria.Engine.SaveSystem;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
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
	internal class Melee : Player
	{
		// using shotCooldown for meele attack CD
		// currentAmmo, maxAmmo for sword durability? recharge for ult repair
		Sword sword;
		int invulnerabilityDuration; // player gains invunerability after dashing
		int remainingInvulnerabilityCounter = 0;

		public Melee(float X = 100, float Y = 100, int width = 8, int height = 8,
				  double movementSpeed = 3, int dashSpeed = 10, int dashDuration = 8, double projSpeed = 5,
				  int shotCooldown = 10, int dashCooldown = 60, int currentHP = 150, int maxHP = 200, int healAmount = 50,
				  int currentAmmo = 30, int maxAmmo = 30, int ultCD = 200,
				  int attackDmg = 100, int invulnerabilityDuration = 60)

			: base(X, Y, width, height, movementSpeed, dashSpeed, dashDuration, projSpeed, shotCooldown, dashCooldown, currentHP, maxHP, healAmount, currentAmmo, maxAmmo, attackDmg, ultCD)
		{
			sword = new Sword(X, Y, Direction, projSpeed, attackDmg);
			this.invulnerabilityDuration = invulnerabilityDuration;

			// todo : textures
			TextureManager.LoadMTexture("wizard_idle", @"Objects\lizard_idle.png", new Vector2(8, 22), 4);
			TextureManager.LoadMTexture("wizard_move", @"Objects\lizard_run.png", new Vector2(8, 22), 4);
			Texture = TextureManager.Get("wizard_idle");

			//prepare sprite for projectiles
			TextureManager.LoadMTexture("projectile_blue", @"Objects\projectiles\projectile_blue.png", new Vector2(8, 8), 1);


			//get ui sprites
			UIHealthTexture = TextureManager.LoadMTexture("UIHeartSprite", @"Objects\UI\healthOrb.png", new Vector2(0, 0), 2);
			UIAmmoTexture = TextureManager.LoadMTexture("UIAmmoSprite", @"Objects\UI\manaOrb.png", new Vector2(0, 0), 2);
		}

		public override void takeDamage(int amount)
		{
			if (remainingInvulnerabilityCounter == 0)
			{
				currentHP -= amount;
				if (currentHP <= 0)
				{
					SoundManager soundManager = new SoundManager("/Sounds/Player_Damage.wav");
					soundManager.PlaySound(0.05f);
					Destroy();
					SaveLoadSystem.DeleteSaveFile();
					Level.Load(new DeathScreen());
				}
			}
		}

		public override void OnDestroy()
		{
			sword.Destroy();
			base.OnDestroy();
		}

		public override void OnDraw() // todo
		{
			base.OnDraw();
			Hitbox.Draw();
		}

		public override void OnLogic()
		{
			if (Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);

			if (remainingInvulnerabilityCounter > 0) // todo: add invunerable texture
			{
				remainingInvulnerabilityCounter--;
			}

			if (remainingShotCooldown > 0) remainingShotCooldown--;
			if (remainingDashCooldown > 0) remainingDashCooldown--;
			if (remainingUltCooldown > 0) remainingUltCooldown--;
			else ultimateUp = true;


			if (healUp)
			{
				Heal();
			}

			if (Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT) && remainingShotCooldown == 0)
			{
				remainingShotCooldown = shotCooldown;
				sword.Hit();
			}

			if (ultimateUp && Raylib.IsKeyDown(KeyboardKey.KEY_F))
			{
				ultimateUp = false;
				remainingUltCooldown = ultCD;

				
				for (int i = 0; i < 360; i += 60)
				{
					new MeleeUltProj(this, i, attackDmg);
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
				|| Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(DestroyableObsticle)) != null)
				{
					dashing = false;
					Speed = 0;
					dashDurationCounter = 0;
					remainingInvulnerabilityCounter = invulnerabilityDuration; // meele invunerable after dash

					// continue dash if it ends with the player in a hole obsticle
					if (Method.EntityCollisionPlace(this, X, Y, typeof(HoleObsticle)) != null)
					{
						dashing = true;
						Speed = dashSpeed;
					}
				}

				Texture = TextureManager.Get("wizard_move");
				TextureSpeed = 0.05f;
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

							Texture = TextureManager.Get("wizard_move");
							TextureSpeed = 0.05f;
						}
						else if (moveDirectionY != 0 && Method.EntityCollisionPlace(this, X, Y + moveDirectionY * (float)Speed, typeof(CollisionObsticle)) == null) // only coliding on x-axis
						{
							Direction = moveDirectionY == -1 ? 90 : -90; // change to vertical direction

							Texture = TextureManager.Get("wizard_move");
							TextureSpeed = 0.05f;
						}
						else
						{ // stop movement on collision
							Speed = 0;
							Direction = 0;

							Texture = TextureManager.Get("wizard_idle");
							TextureSpeed = 0.05f;
						}
					}
					else
					{
						Speed = movementSpeed;
						Direction = newDirection;

						Texture = TextureManager.Get("wizard_move");
						TextureSpeed = 0.05f;

						if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_RIGHT) && remainingDashCooldown == 0)
						{
							Dash();
						}
					}
				}
				else // player idle
				{
					Direction = 0;
					Speed = 0;

					if (Raylib.IsKeyDown(KeyboardKey.KEY_R) && currentAmmo <= maxAmmo)
					{

						recharging = true;
					}

					Texture = TextureManager.Get("wizard_idle");
					TextureSpeed = 0.05f;
				}
			}
		}
	}
}
