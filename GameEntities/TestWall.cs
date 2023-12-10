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
    public int width;
    public int height;

    public TestWall(float x, float y, int width, int height) 
    {
	  X = x;
	  Y = y;
	  this.width = width;
	  this.height = height;

	  Hitbox.Set(width, height);
	}

    public override void OnDraw()
    {
      Hitbox.Draw();
    }
  }
}
