using System.Numerics;

using Raylib_cs;
using Aventuria.Methods;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using Aventuria.TextureManagement;
using Aventuria.GameEntities.Obsticle;
using Aventuria.GameLevels;

namespace Aventuria.GameEntities
{
    internal class Player : Entity
    {
        double currentHP;
        public double maxHP;
        public double movementSpeed;
        double dashSpeed;
        double dashDuration;
        double projDamage;
        double projSpeed;
        int dashCooldown;
        int shotCooldown;
        int healAmount;
        int maxAmmo;
        int currentAmmo;

        public bool hasKey = false;
        bool ultimateUp = true;
        bool dashing = false;
        bool healUp = true;
        int dashDurationCounter = 0;
        int remainingShotCooldown = 0;
        int remainingDashCooldown = 0;

        public Player(float X = 100, float Y = 100, int width = 8, int height = 8,
                      double movementSpeed = 3.5, int dashSpeed = 20, int dashDuration = 10, double projSpeed = 5,
                      int shotCooldown = 10, int dashCooldown = 120, int currentHP = 150, int maxHP = 200,
                      int maxAmmo = 100, double projDamage = 50, int healAmount = 50)
        {
            Hitbox.Set(width, height, new Vector2(4, 4));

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
            this.maxAmmo = maxAmmo;

            this.currentAmmo = maxAmmo;

            View.followEntity = this;

            TextureManager.LoadMTexture("wizard_idle", @"Objects\wizard_idle.png", new Vector2(11, 12), 2);
            TextureManager.LoadMTexture("wizard_move", @"Objects\wizard_move.png", new Vector2(11, 12), 2);
            Texture = TextureManager.Get("wizard_idle");
        }

        public void takeDamage(double amount)
        {
            currentHP -= amount;
            if (currentHP <= 0)
            {
                Destroy();
                // todo: end game on player death
                Level.Load(new DeathScreen());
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
            currentAmmo--;

            Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

            double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

            new Projectile(X, Y, projectileDirection, projSpeed); // fix projectile position

            remainingShotCooldown = shotCooldown;

            //View.SetScreenshake(2, 4);
        }

        private void Ultimate()
        {
            ultimateUp = false;

            Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

            double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

            double nr = 3;
            for (double i = -nr; i <= nr; i++)
            {
                new UltimateProjectile(i / nr, X, Y, projectileDirection, projSpeed); // fix projectile position
            }
        }

        public override void BeginDraw()
        {
            //Hitbox.Draw();
        }

        public override void OnLogic()
        {
			if(Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);

            if (remainingShotCooldown > 0) remainingShotCooldown--;
            if (remainingDashCooldown > 0) remainingDashCooldown--;

            if (Raylib.IsKeyDown(KeyboardKey.KEY_Q))
            {
                Heal();
            }

            if (currentAmmo > 0 && Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT) && remainingShotCooldown == 0)
            {
                ShootProjectile();
            }

            if (ultimateUp && Raylib.IsKeyDown(KeyboardKey.KEY_F))
            {
                Ultimate();
            }

            if (dashing)
            {
                dashDurationCounter++;

                // end dash on  end of duration or collision with wall
                if (dashDurationCounter >= dashDuration
                || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(ColumnObsticle)) != null
                || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(Wall)) != null)
                {
                    dashing = false;
                    Speed = 0;
                    dashDurationCounter = 0;

                    View.SetScreenshake(4, 8);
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

                    Texture = TextureManager.Get("wizard_idle");
                    TextureSpeed = 0.05f;
                }
            }
        }
        public void PlacePlayer(float X, float Y)
        {
            this.X = X;
            this.Y = Y;
        }

        public double ProjDamage { get => projDamage; set => projDamage = value; }
        public int CurrentAmmo { get => currentAmmo; set => currentAmmo = value; }
        public int RemainingDashCooldown { get => remainingDashCooldown; set => remainingDashCooldown = value; }
        public double CurrentHP { get => currentHP; set => currentHP = value; }
        public double MaxHP { get => maxHP; set => maxHP = value; }
        public double MovementSpeed { get => movementSpeed; set => movementSpeed = value; }
        public double DashSpeed { get => dashSpeed; set => dashSpeed = value; }
        public double DashDuration { get => dashDuration; set => dashDuration = value; }
        public double ProjDamage1 { get => projDamage; set => projDamage = value; }
        public double ProjSpeed { get => projSpeed; set => projSpeed = value; }
        public int DashCooldown { get => dashCooldown; set => dashCooldown = value; }
        public int ShotCooldown { get => shotCooldown; set => shotCooldown = value; }
        public int HealAmount { get => healAmount; set => healAmount = value; }
        public int MaxAmmo { get => maxAmmo; set => maxAmmo = value; }
        public bool HasKey { get => hasKey; set => hasKey = value; }
        public bool UltimateUp { get => ultimateUp; set => ultimateUp = value; }
        public bool Dashing { get => dashing; set => dashing = value; }
        public bool HealUp { get => healUp; set => healUp = value; }
        public int DashDurationCounter { get => dashDurationCounter; set => dashDurationCounter = value; }
        public int RemainingShotCooldown { get => remainingShotCooldown; set => remainingShotCooldown = value; }
        public int RemainingDashCooldown1 { get => remainingDashCooldown; set => remainingDashCooldown = value; }
    }

}
