using System.Numerics;

using Raylib_cs;
using Aventuria.Methods;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using Aventuria.TextureManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;
using Aventuria.Engine.SaveSystem;
using Aventuria.Engine.Methods;
using Aventuria.GameLevels.Layout.Interface;
using System.Security.Cryptography.X509Certificates;
using Aventuria.GameEntities.Enemies;

namespace Aventuria.GameEntities
{
    internal class Player : Entity
    {
		public double currentHP;
        public double maxHP;
        public double movementSpeed;
		public double dashSpeed;
		public double dashDuration;
		public double projDamage;
		public double projSpeed;
		public int dashCooldown;
		public int shotCooldown;
		public int maxAmmo;
		public int currentAmmo;
        public int ultCD;

        public bool hasKey = false;
		public bool ultimateUp = true;
		public bool dashing = false;
		public bool healUp = false;
		public int dashDurationCounter = 0;
		public int remainingShotCooldown = 0;
		public int remainingDashCooldown = 0;
		public int remainingUltCooldown = 0;
		public int healAmount;
		
		private int hurtCooldown = 0;

		public bool recharging = false;

        public Inventory inventory;

		private ManagedTexture wandTexture = TextureManager.LoadMTexture("wizardWand", @"Objects\wand.png", new Vector2(0, 3), 1);
		private int wandDistance = 6;
		private int wandSmokeTimer = 10;

		private ManagedTexture UIDarkness = TextureManager.LoadMTexture("UIDarkness", @"Objects\UI\darkness.png", new Vector2(540, 540), 1);

        public Player(float X = 100, float Y = 100, int width = 8, int height = 8,
                      double movementSpeed = 2.5, int dashSpeed = 10, int dashDuration = 15, double projSpeed = 5,
                      int shotCooldown = 10, int dashCooldown = 120, int currentHP = 150, int maxHP = 200,
					  int currentAmmo = 30, int maxAmmo = 60, double projDamage = 50, int ultCD = 300)
        {

			Depth--;

            Hitbox.Set(width, height, new Vector2(4, 4));

            IsPersistent = true;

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
            this.ultCD =  ultCD;

            this.currentAmmo = currentAmmo;
            this.maxAmmo = maxAmmo;
            this.healAmount = maxHP / 2;

            View.followEntity = this;

            TextureManager.LoadMTexture("wizard_idle", @"Objects\wizard_idle.png", new Vector2(11, 12), 2);
            TextureManager.LoadMTexture("wizard_move", @"Objects\wizard_move.png", new Vector2(11, 12), 2);
			TextureManager.LoadMTexture("wizard_hurt", @"Objects\wizard_hurt.png", new Vector2(11, 12), 2);
            Texture = TextureManager.Get("wizard_idle");
        }

        public void takeDamage(double amount)
        {
			if(hurtCooldown > 0) return;
			hurtCooldown = 20;

			View.SetScreenshake(2,20);

            currentHP -= amount;
            if (currentHP <= 0)
            {
                Destroy();
                SaveLoadSystem.DeleteSaveFile();
                Level.Load(new DeathScreen());
            }
        }

        private void Dash()
        {
            if (Speed > 0 && dashDurationCounter == 0) // Dash into current direction. Only while already moving and dash not on CD.
            {
                remainingDashCooldown = dashCooldown;
                dashing = true;
            }
        }

        private void Heal()
        {
            if (currentHP < maxHP)
            {
				currentHP = Math.Clamp(currentHP + healAmount, 0, maxHP);
                healUp = false;
            }
        }



		private void ShootProjectile()
        {
            currentAmmo--;

            Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

            double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

            new Projectile(
				(float)(X + Method.LengthDirectionX(wandDistance + wandTexture.Width - 4, projectileDirection)), 
				(float)(Y + Method.LengthDirectionY(wandDistance + wandTexture.Width - 4, projectileDirection)), 
				projectileDirection, 
				projSpeed, 
				TextureManager.LoadMTexture("projectile_purple", @"Objects\projectiles\projectile_purple.png", new Vector2(8, 8), 1)
			);

            remainingShotCooldown = shotCooldown;

            //View.SetScreenshake(2, 4);
        }

        private void Ultimate()
        {
            ultimateUp = false;
            remainingUltCooldown = ultCD;

            Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

            double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

            double nr = 3;
            for (double i = -nr; i <= nr; i++)
            {
                new UltimateProjectile(
					i / nr, 
					X, 
					Y, 
					projectileDirection, 
					projSpeed,
					TextureManager.LoadMTexture("projectile_purple", @"Objects\projectiles\projectile_purple.png", new Vector2(8, 8), 1)
				);
            }
        }

		public int rechargingCounter = 0;

		public override void OnLogic()
        {
            if (Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);

            if (remainingShotCooldown > 0) remainingShotCooldown--;
            if (remainingDashCooldown > 0) remainingDashCooldown--;
            if (remainingUltCooldown > 0) remainingUltCooldown--;
            else ultimateUp = true;

            if (healUp)
            {
                Heal();
            }

            if (Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT) && remainingShotCooldown == 0 && currentAmmo > 0 && !recharging)
            {
                ShootProjectile();
            }

            if (ultimateUp && Raylib.IsKeyDown(KeyboardKey.KEY_F))
            {
                Ultimate();
            }

            if (recharging)
            {
                Speed = 0;
                if (currentAmmo == maxAmmo)
                {
                    recharging = false;
                }
                else
                {
                    currentAmmo += 1;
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


                //|| Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(SecretDoor)) != null)
                {

                    // continue dash if it ends with the player in a hole obsticle
					dashing = false;
					Speed = 0;
					dashDurationCounter = 0;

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
                        else if (Raylib.IsKeyDown(KeyboardKey.KEY_R) && currentAmmo <= maxAmmo)
                        {
                            recharging = true;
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


				//hurt
				if(hurtCooldown > 0) {
					hurtCooldown--;

					Texture = TextureManager.Get("wizard_hurt");
				}


				if(wandSmokeTimer > 0) wandSmokeTimer--;
				else {
					double dir = Method.PointDirection(X, Y, Method.GetMouseWorldX(), Method.GetMouseWorldY());

					Entity particle = new FXParticle(
						(float)(X + Method.LengthDirectionX(wandDistance + wandTexture.Width - 4, dir)), 
						(float)(Y + Method.LengthDirectionY(wandDistance + wandTexture.Width - 4, dir)), 
						TextureManager.LoadMTexture("wizardWandSmoke", @"Objects\projectiles\wizardWandSmoke.png", new Vector2(8, 8), 3)
					);
				
					particle.Direction = 90;
					particle.Speed = 0.5f;
					particle.Depth = Depth+1;
					
					wandSmokeTimer = Program.GameRandom.Next(12,22);
				}
            }
        }
        public void PlacePlayer(float X, float Y)
        {
            this.X = X;
            this.Y = Y;
        }


		public override void OnDraw() {
			DrawSelf();

			double dir = Method.PointDirection(X, Y, Method.GetMouseWorldX(), Method.GetMouseWorldY());

			TextureManager.DrawMTextureExt(
				wandTexture, 
				0, 
				(int)(X + Method.LengthDirectionX(wandDistance, dir)), 
				(int)(Y + Method.LengthDirectionY(wandDistance, dir)), 
				1, 
				1, 
				(float)dir,
				Color.WHITE
			);
		}

		public override void BeginGUI() {
			TextureManager.DrawMTexture(UIDarkness, 0, Defaults.WindowWidth / 2, Defaults.WindowHeight / 2);
		}
	}
}
