using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

using System.Numerics;

namespace Aventuria
{
  internal class View
  {
    int windowWidth;

    int windowHeight;

    int targetFPS;

    float targetX;

    float targetY;

    Camera2D camera = new Camera2D();

    Entity followEntity;

    float delay;

    int screenShakeStrength;

    int screenShakeLeft;

    public void SetTargetPosition(float x, float y) 
    {
      //
    }
  }
}
