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
    private double currentHP = 170;
    private double maxHP = 200;

    private bool HealUp = true;

    private double movementSpeed = 4;
    private double dashSpeed = 20; 
    private double dashDuration = 0.1;
    private int dashCD = 3;

    private DateTime timeOfLastDash; // initialize this?
    private bool dashing = false;

    Projectile[] projectiles;
    private int maxAmmunition = 100;
    private double projectileSpeed = 15;
    int shotCounter = 0;

    public Player()
    {
      // Todo: spawn position 
      IsPersistent = true;

      // trying some things
      projectiles = new Projectile[maxAmmunition];
      for (int i = 0; i < maxAmmunition; i++)
      {
        projectiles[i] = new Projectile(200-i*5f,160,0,0); // initialize projectiles
      }
    }

    public override void OnLogic()
    {
      if (Raylib.IsKeyDown(KeyboardKey.KEY_E))
      {
        Heal();
      }

      if (Raylib.IsMouseButtonDown(MouseButton.MOUSE_BUTTON_LEFT))
      {
        ShootProjectile(); // todo: delay between shots
      }

      if (dashing)
      {
        double dashTimePassed = (DateTime.Now - timeOfLastDash).TotalSeconds;

        if (dashTimePassed > dashDuration) // dash over
        {
          Speed = movementSpeed;
          dashing = false;
        }
      }
      else
      {
        int moveDirectionX = (int)Raylib.IsKeyDown(KeyboardKey.KEY_D) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_A);
        int moveDirectionY = (int)Raylib.IsKeyDown(KeyboardKey.KEY_S) - (int)Raylib.IsKeyDown(KeyboardKey.KEY_W);

        Vector2 moveDirection = new(moveDirectionX, moveDirectionY);

        if (moveDirection != new Vector2(0, 0)) // player is moving
        {
          Speed = movementSpeed;

          Direction = Method.PointDirection(new Vector2(0, 0), moveDirection);

          if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_BUTTON_RIGHT))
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
      bool dashUp = (DateTime.Now - timeOfLastDash).TotalSeconds > dashCD;

      if (Speed > 0 && dashUp) // Dash into current direction. Only while already moving and dash not on CD.
      {
        timeOfLastDash = DateTime.Now;
        dashing = true;
        Speed = dashSpeed;
      }
    }

    private void Heal()
    {
      if (HealUp && currentHP < maxHP)
      {
        double heal = 50;
        currentHP = currentHP + heal - (currentHP + heal) % maxHP; // heal up to full hp
        HealUp = false;
      }
    }

    private void ShootProjectile()
    {
      // Todo determine mouse angle from player
      Vector2 mousePos = new Vector2((float)Method.GetMouseWorldX(), (float)Method.GetMouseWorldY());

      if (shotCounter >= 100) // no more ammunition
      {
        return;
      }

      double projectileDirection = Method.PointDirection(this.Position, mousePos); // angle of player position and cursor position

      projectiles[shotCounter].Speed = projectileSpeed;
      projectiles[shotCounter].Position = this.Position;
      projectiles[shotCounter].Direction = projectileDirection;

      shotCounter++;
    }

    public override void OnDraw()
    {

      double cd = Math.Round((dashCD - (DateTime.Now - timeOfLastDash).TotalSeconds), 0);
      if (cd <= 0) cd = 0;

      // Player graphic for now
      Raylib.DrawRectangle((int)this.X, (int)this.Y, 20, 20, Color.RED);

      Raylib.DrawText("Dash (Right Click) CD: " + cd + "\nHeal Up (E): " + HealUp + "\nHP: " + currentHP + " / " + maxHP + "\nX: " + Math.Round(X, 1) + "\nY: " + Math.Round(Y, 1) + "\nDirection: " + Direction, -300, -160, 20, Color.BLACK);

    }
  }
}
