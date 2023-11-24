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
  public static class View
  {
    public static int windowWidth = 1000;

    public static int windowHeight = 1000   ;

    public static int targetFPS = 60;

    public static float delay;

    private static float targetX;	//maybe target X and Y should be a point with fields to access the values?

    private static float targetY;	//target x and y should only be changed using SetTargetPosition (outside of the view class), setting these to private

    public static Entity? followEntity;

    private static Camera2D camera = new Camera2D(
		new Vector2((float)(windowWidth * 0.5), (float)(windowHeight * 0.5)),
		new Vector2(0, 0),
		0.0f,
		1.0f
	);
	public static Camera2D Camera {	//I don't think we need to change the camera so for now I'll only put a get
		get { return camera; }
	}

    private static int screenShakeStrength;	//we don't need the screenshake stuff right now but when we do add it it should only be set through a method

    private static int screenShakeLeft;

    public static void SetTargetPosition(float x, float y, bool jump)
    {
      targetX = x;

      targetY = y;

      if (jump)
      {
        View.camera.Target = new Vector2(targetX, targetY);
      }
    }

    public static void Update() // without screenshake for now
    {
      if (followEntity != null)
      {
        targetX = followEntity.X;

        targetY = followEntity.Y;
      }
      SetTargetPosition(targetX, targetY, true);
    }
  }
}
