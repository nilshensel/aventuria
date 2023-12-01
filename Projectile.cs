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
    int lifeTimer = 600;
    public Projectile(float X, float Y, double Direction, double Speed)
    {
      SetHitbox(6, 6, true);

      // todo: fix x, y
      this.X = X;
      this.Y = Y;
      this.Direction = Direction;
      this.Speed = Speed;
    }

    public override void OnLogic()
    {
      if (lifeTimer > 0) lifeTimer--;
      else Destroy();
    }
  }
}
