using System.Numerics;

using Raylib_cs;
using Aventuria.Methods;
using Aventuria.GameEntities;

namespace Aventuria
{
    internal class Player : Entity
  {
    double currentHP;
    double maxHP;
    double movementSpeed;
    double dashSpeed;
    double dashDuration;
    double projSpeed; 
    int dashCooldown;
    int shotCooldown;

    bool dashing = false;
    public bool healUp = true;
    int dashDurationCounter = 0;
    int remainingShotCooldown = 0;
    int remainingDashCooldown = 0; 
    int healAmount = 50;

    // todo
    public void takeDamage(double amount)
    {
      currentHP -= amount;
      if (currentHP <= 0)
      {
        Destroy();
      }
    }


    // todo properties for the items

    public Player(int X = 0, int Y = 0, int width = 30, int height = 30, 
                  double movementSpeed = 5, int dashSpeed = 15, int dashDuration = 10, double projSpeed = 20,
                  int shotCooldown = 12, int dashCooldown=120, int currentHP=150, int maxHP=200)
    {
      Hitbox.Set(6,6);
      IsPersistent = true;
      Friction = 0;

      // Todo: fix spawn position 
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
    }


        public override void OnDraw()
        {
            Raylib.DrawRectangle((int)X, (int)Y, (int)Hitbox.Width, (int)Hitbox.Height, Color.WHITE);
        }
        public override void OnLogic()
    {

      if (remainingShotCooldown > 0) remainingShotCooldown--;
      if (remainingDashCooldown > 0) remainingDashCooldown--;

      if (Raylib.IsKeyDown(KeyboardKey.KEY_E))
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

        if (dashDurationCounter >= dashDuration) // dash over
        {
          Speed = movementSpeed;
          dashing = false;
          dashDurationCounter = 0;
        }
      }
      else 
      {
        int moveDirectionX = (int)Raylib.IsKeyDown(KeyboardKey.KEY_D) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_A);
        int moveDirectionY = (int)Raylib.IsKeyDown(KeyboardKey.KEY_S) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_W);

        Vector2 moveDirection = new(moveDirectionX, moveDirectionY);

        if (moveDirection != Vector2.Zero) // player is moving
        {
          Speed = movementSpeed;

          Direction = Method.PointDirection(Vector2.Zero, moveDirection);

          if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_RIGHT) && remainingDashCooldown == 0)
          {
            Dash();
          }
        }
        else // player idle
        {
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

      double projectileDirection = Method.PointDirection(this.Position, mousePos); // angle of player position and cursor position

      Projectile p = new(X+12, Y+12, projectileDirection, projSpeed);

      remainingShotCooldown = shotCooldown;
    }
  }
}
