using Aventuria.Collision;
using Aventuria.Engine.Methods;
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
    internal class Wizard : Player
    {
        private ManagedTexture darknessTexture = TextureManager.LoadMTexture("playerDarknessWizard", @"Objects\UI\darkness_new.png", new Vector2(400, 400), 1);

        public Wizard(float X = 100, float Y = 100, int width = 8, int height = 8,
          double movementSpeed = 2.5, int dashSpeed = 8, int dashDuration = 15, double projSpeed = 5,
          int shotCooldown = 20, int dashCooldown = 120, int currentHP = 150, int maxHP = 150, int healAmount = 50,
          int currentAmmo = 30, int maxAmmo = 60, int projDamage = 50, int ultCD = 180)

            : base(X, Y, width, height, movementSpeed, dashSpeed, dashDuration, projSpeed, shotCooldown, dashCooldown, currentHP, maxHP, healAmount, currentAmmo, maxAmmo, projDamage, ultCD)
        {
            idleTexture = TextureManager.LoadMTexture("wizard_idle", @"Objects\wizard_idle.png", new Vector2(10, 10), 4);
            movingTexture = TextureManager.LoadMTexture("wizard_move", @"Objects\wizard_move.png", new Vector2(10, 10), 6);
			hurtTexture = TextureManager.LoadMTexture("wizard_hurt", @"Objects\wizard_hurt.png", new Vector2(10, 10), 2);

        }

        public void ShootProjectile()
        {
            currentAmmo--;

            Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

            double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

            new WizardProj(X, Y, projectileDirection, projSpeed, attackDmg); // fix projectile position

            remainingShotCooldown = shotCooldown;
        }

        public void Ultimate()
        {
            ultimateUp = false;
            remainingUltCooldown = ultCD;

            Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

            double projectileDirection = Method.PointDirection(Position, mousePos); // angle of player position and cursor position

            double nr = 3;
            for (double i = -nr; i <= nr; i++)
            {
                new WizardUltProj(i / nr, X, Y, projectileDirection, projSpeed, attackDmg); // fix projectile position
            }
        }

        public override void OnLogic()
        {
            if (Method.GetMouseWorldX() != X) XScale = Math.Sign(Method.GetMouseWorldX() - X);

            if (remainingShotCooldown > 0) remainingShotCooldown--;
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

            if (Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT) && remainingShotCooldown == 0 && currentAmmo > 0 && !recharging)
            {
                ShootProjectile();
            }
            else if(Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT) && remainingShotCooldown == 0 && currentAmmo == 0 && !recharging)
            {
                SoundManager soundManager = new SoundManager("/Sounds/Player_Projectile_Empty.wav");
                soundManager.PlaySound(0.02f);
                remainingShotCooldown = shotCooldown;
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
                if ((dashDurationCounter >= dashDuration
                || Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(CollisionObsticle)) != null)
                && Method.EntityCollisionPlace(this, X + (float)HorizontalSpeed, Y + (float)VerticalSpeed, typeof(HoleObsticle)) == null)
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
                        SoundManager soundManager = new SoundManager("/Sounds/Reload.wav");
                        soundManager.PlaySound(0.1f);
                        recharging = true;
                    }
                }

            }
        }
        public override void EndDraw()
        {
            TextureManager.DrawMTexture(darknessTexture, 0, (int)X, (int)Y);
        }
    }
}