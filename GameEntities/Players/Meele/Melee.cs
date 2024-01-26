using Aventuria.Engine.SaveSystem;
using Aventuria.Engine.SoundManagement;
using Aventuria.GameEntities.Enemies;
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
		Baton baton;
		int invulnerabilityDuration; // player gains invunerability after dashing
		int remainingInvulnerabilityCounter = 0;

		public Melee(float X = 100, float Y = 100, int width = 8, int height = 8,
				  double movementSpeed = 2.5, int dashSpeed = 8, int dashDuration = 8, double projSpeed = 5,
				  int shotCooldown = 20, int dashCooldown = 180, int currentHP = 200, int maxHP = 200, int healAmount = 50,
				  int currentAmmo = 30, int maxAmmo = 30, int ultCD = 360,
				  int attackDmg = 8, int invulnerabilityDuration = 60) 

			: base(X, Y, width, height, movementSpeed, dashSpeed, dashDuration, projSpeed, shotCooldown, dashCooldown, currentHP, maxHP, healAmount, currentAmmo, maxAmmo, attackDmg, ultCD)
		{
			baton = new Baton(X, Y, Direction, projSpeed, attackDmg, shotCooldown);

			this.invulnerabilityDuration = invulnerabilityDuration;

			idleTexture = TextureManager.LoadMTexture("meleePlayerIdle", @"Objects\melee_idle.png", new Vector2(10, 10), 4);
            movingTexture = TextureManager.LoadMTexture("meleePlayerRun", @"Objects\melee_run.png", new Vector2(10, 10), 6);
			hurtTexture = TextureManager.LoadMTexture("meleePlayerHurt", @"Objects\melee_hurt.png", new Vector2(10, 10), 2);
		}

		private ManagedTexture wandTexture = TextureManager.LoadMTexture("baton", @"Objects\baton.png", new Vector2(2, 20), 1);

		public override void OnDraw() // draw baton and player 
		{
			int flip = 1;
			if (Method.GetMouseWorldX() != X) flip = Math.Sign(Method.GetMouseWorldX() - X); // for flipping texture

			double dir = Method.PointDirection(X, Y, Method.GetMouseWorldX(), Method.GetMouseWorldY());

			if (remainingShotCooldown > 0)
			{
				TextureManager.DrawMTextureExt(
					wandTexture,
					0,
					(int)(X) + flip,
					(int)(Y),
					1,
					flip,
					(float)dir - flip * remainingShotCooldown * 5,
					Color.WHITE
				);
			}
			else
			{
				TextureManager.DrawMTextureExt(
					wandTexture,
					0,
					(int)(X) + flip,
					(int)(Y),
					1,
					flip,
					(float)dir,
					Color.WHITE
				);
			}

			DrawSelf(); // Draw player
		}

		public override void takeDamage(int amount)
		{
			if(remainingInvulnerabilityCounter > 0) return;
			base.takeDamage(amount);
		}

		public override void OnDestroy()
		{
			baton.Destroy();
			base.OnDestroy();
		}

		public override void OnLogic()
		{
			if (Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);

			if (remainingInvulnerabilityCounter > 0) // todo: add invunerable texture
			{
				remainingInvulnerabilityCounter--;
			}

			if (!dashing && Method.EntityCollisionPlace(this, Position, typeof(CollisionObsticle)) != null)
			{
				takeDamage(maxHP / 10); // take damage if player is stuck in a wall after a dash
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
				baton.Hit();
			}

			if (ultimateUp && Raylib.IsKeyDown(KeyboardKey.KEY_F))
			{
				ultimateUp = false;
				remainingUltCooldown = ultCD;

				
				for (int i = 0; i < 360; i += 60)
				{
					new MeleeUltProj(this, i, 50);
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
				}

			}
            if (Raylib.IsKeyDown(KeyboardKey.KEY_C) && Raylib.IsKeyDown(KeyboardKey.KEY_H))
            {
                Cheats();
                baton.attackDmg = 1000;
            }
        }
	}
}
