using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
  internal class TestWall : Entity
  {
    public TestWall(float width, float height, float x, float y) 
    {
      X = x;
      Y = y;
      Hitbox.Set(width, height);
    }

    public override void OnDraw()
    {
      Raylib.DrawRectangleLines((int) X, (int)Y, 32, 64, Color.RED);
    }
  }
}
