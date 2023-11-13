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
  static class View
  {
    static int windowWidth;

    static int windowHeight;

    static int targetFPS;

    static float targetX;

    static float targetY;

    static Camera2D camera = new Camera2D();

    static Entity followEntity;

    static float delay;

    static int screenShakeStrength;

    static int screenShakeLeft;

    static public void SetTargetPosition(float x, float y) 
    {
      //
    }
  }
}
