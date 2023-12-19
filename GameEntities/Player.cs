using System.Numerics;

using Raylib_cs;
using Aventuria.Methods;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using Aventuria.TextureManagement;

namespace Aventuria.GameEntities
{
  internal class Player : Entity
  {
	double currentHP;
	double maxHP;
	double movementSpeed;
	double dashSpeed;
	double dashDuration;
	double projDamage;
	double projSpeed;
	int dashCooldown;
	int shotCooldown;
	int healAmount;

	int currentAmmo; 
	int maxAmmo; 

	bool dashing = false;
	bool healUp = true;
	int dashDurationCounter = 0;
	int remainingShotCooldown = 0;
	int remainingDashCooldown = 0;

	public bool HealUp { get => healUp; set => healUp = value; }
	public double DamageAmount { get => projDamage; set => projDamage = value; }

	// todo
	public void takeDamage(double amount)
	{
	  currentHP -= amount;
	  if (currentHP <= 0)
	  {
		Destroy();
	  }
	}

	public Player(float X = 100, float Y = 100, int width = 8, int height = 8, 
				  double movementSpeed = 3.5, int dashSpeed = 20, int dashDuration = 10, double projSpeed = 10,
				  int shotCooldown = 10, int dashCooldown = 120, int currentHP = 150, int maxHP = 200, double projDamage = 50, int healAmount = 50)
	{
	  Hitbox.Set(width, height, new Vector2(8, 5));

	  IsPersistent = true;
	  Friction = 1;

	  this.X = X;
	  this.Y = Y;
	  this.movementSpeed = movementSpeed;
	  this.dashSpeed = dashSpeed;
	  this.dashDuration = dashDuration;
	  this.projSpeed = projSpeed;
	  this.shotCooldown = shotCooldown;
	  this.dashCooldown = dashCooldown;
	  this.currentHP = currentHP;
	  this.maxHP = maxHP;
	  this.dashSpeed = dashSpeed;
	  this.projDamage = projDamage;
	  this.healAmount = healAmount;

	  View.followEntity = this;

	  //TextureManager.LoadMTexture("wizard_idle", @"Objects\wizard_idle.png", new Vector2(14, 12), 2);
	  //TextureManager.LoadMTexture("wizard_move", @"Objects\wizard_move.png", new Vector2(14, 12), 2);
	  //Texture = TextureManager.Get("wizard_idle");
	}

    public override void BeginDraw()
	{
	  Hitbox.Draw();
	}

	public override void OnLogic()
	{
	  if (remainingShotCooldown > 0) remainingShotCooldown--;
	  if (remainingDashCooldown > 0) remainingDashCooldown--;

	  if (Raylib.IsKeyDown(KeyboardKey.KEY_Q))
	  {
		Heal();
	  }

	  if (Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT) && remainingShotCooldown == 0)
	  {
		ShootProjectile();
	  }

	  if (dashing)
	  {
		dashDurationCounter++;

		// end dash on  end of duration or collision with wall
		if (dashDurationCounter >= dashDuration
		|| Method.EntityCollisionPlace(this, X + (float) HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null
		|| Method.EntityCollisionPlace(this, X + (float) HorizontalSpeed, Y + (float) VerticalSpeed, typeof(Wall)) != null)
		{
		  dashing = false;
		  Speed = 0;
		  dashDurationCounter = 0;

		  View.SetScreenshake(4, 8);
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

		  // if collision stop movement
		  if (Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null
			  || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null)
		  {
			if (moveDirectionX != 0 && Method.EntityCollisionPlace(this, X + moveDirectionX*(float)Speed, Y, typeof(Wall)) == null) { // only coliding on y-axis
			  Direction = moveDirectionX == -1 ? 180 : 0; // change to horizontal direction
			  // add texture
			}
			else if (moveDirectionY != 0 && Method.EntityCollisionPlace(this, X, Y + moveDirectionY * (float)Speed, typeof(Wall)) == null) // only coliding on x-axis
			{ 
			  Direction = moveDirectionY == -1 ? 90 : -90; // change to vertical direction
			  // add texture
			}
			else {
			  Speed = 0;
			  Direction = 0;
			}
		  }
		  else // no collision
		  {
            //Texture = TextureManager.Get("wizard_move");
            //TextureSpeed = 0.05f;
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
            //Texture = TextureManager.Get("wizard_idle");
            //TextureSpeed = 0.05f;
            Direction = 0;
			Speed = 0;
		}
	  }
	}

	private void Dash()
	{
	  if (Speed > 0 && dashDurationCounter == 0) // Dash into current direction. Only while already moving and dash not on CD.
	  {
		remainingDashCooldown = dashCooldown;
		dashing = true;
		Speed = dashSpeed;
	  }
	}

	private void Heal()
	{
	  if (healUp && currentHP < maxHP)
	  {
		currentHP = currentHP + healAmount - (currentHP + healAmount) % maxHP; // heal up to full hp
		healUp = false;
	  }
	}

	private void ShootProjectile()
	{
	  Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

	  double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

	  Projectile p = new Projectile(X, Y, projectileDirection, projSpeed); // fix projectile position

	  remainingShotCooldown = shotCooldown;

	  View.SetScreenshake(2, 5);
	}
  }
}
