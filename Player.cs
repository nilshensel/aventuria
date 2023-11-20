using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria
{
  internal class Player : Entity
  {
    private double movementSpeed = 5;

    // TODO: acceleration 
    // private double maxSpeed;
    // private double acceleration;

    public double hp = 200;

    public DateTime lastDashTime;
    public double dashSpeed = 15;
    public double dashDuration = 2;
    public int dashCD = 5;

    public Player()
    {
      IsPersistent = true;

      // change to a spawn position defined in levels?
      X = 0;
      Y = 0;

      Speed = 0;
    }

    public void ShootProjectile()
    {

    }

    public void Dash()
    {
      double timeSinceLastDash = (DateTime.Now - lastDashTime).TotalSeconds;

      if (Speed > 0 && timeSinceLastDash > dashCD) // Dash into current direction. Only while already moving
      {
        // TODO
      }
    }

    public override void OnLogic()
    {
      int moveDirectionX = (int)Raylib.IsKeyDown(KeyboardKey.KEY_D) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_A);
      int moveDirectionY = (int)Raylib.IsKeyDown(KeyboardKey.KEY_S) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_W);

      Vector2 moveDirection = new(moveDirectionX, moveDirectionY);

      if (moveDirection != new Vector2(0, 0)) // Player is moving
      {
        Speed = movementSpeed;
        Direction = Method.PointDirection(new Vector2(0, 0), moveDirection);
      }
      else // Player idle
      {
        Direction = 0;
        Speed = 0;
      }
      if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_RIGHT))
      {
        Dash();
      }
    }

    public override void OnDraw()
    {
      Raylib.DrawRectangle((int)this.X, (int)this.Y, 20, 20, Color.RED);
    }
  }
}
