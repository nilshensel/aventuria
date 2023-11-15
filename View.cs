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
    static int windowWidth = 800;

    static int windowHeight = 450;

    static int targetFPS = 60;

    static float delay;

    static float targetX;

    static float targetY;

    static Entity? followEntity;

    static Camera2D camera = new Camera2D();

    camera.target = new Vector2(windowWidth/2.0f, windowHeight/2.0f); // camera position on game start
    //camera.target = new Vector2(followEntity.position.X, followEntity.position.Y); 

    SetTargetFPS(60);

    //static int screenShakeStrength;

    //static int screenShakeLeft;

    static public void SetTargetPosition(float x, float y, bool jump)
    {
      targetX = x;

      targetY = y;

      if (jump)
      {
        camera.target = new Vector2(targetX, targetY);
      }
    }

    static public void Update()
    {
      if (followEntity != null)
      {
        //targetX = 
        //targetY =
      }
      SetTargetPosition(targetX, targetY, true);
    }
  }
}
