using Aventuria.Methods;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria
{
  internal class Projectile : Entity
  {
    public Projectile(float X, float Y, double Direction, double Speed)
    {
      this.X = X;
      this.Y = Y;
      this.Direction = Direction;
      this.Speed = Speed;
    }

    public override void OnDraw()
    {
      Raylib.DrawCircle((int)this.X, (int)this.Y, 2, Color.BLACK);
    }
  }
}
