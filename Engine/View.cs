using System.Numerics;
using Raylib_cs;

namespace Aventuria
{
    public static class View
	{
		#region window
			
			//raylib has no functions to get window width or height so we're tracking them here

			private static int windowWidth = Defaults.WindowWidth;
			private static int windowHeight = Defaults.WindowHeight;
			
			public static int TargetFPS = 60;

			public static string WindowTitle = "Raylib game";


			public static int WindowWidth { get => windowWidth; }
			public static int WindowHeight { get => windowHeight; }
		#endregion

		private static float delay = 1;
		public static float Delay {
			get => delay;
			set => delay = Math.Max(1, value);
		}

		public static float targetX;	//maybe target X and Y should be a point with fields to access the values?

		public static float targetY;	//target x and y should only be changed using SetTargetPosition (outside of the view class), setting these to private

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

		  camera.Target.X += (targetX - camera.Target.X) / delay;
		  camera.Target.Y += (targetY - camera.Target.Y) / delay;
		}


		public static void WindowInit() {
			Raylib.InitWindow(WindowWidth, WindowHeight, WindowTitle);
			Raylib.SetTargetFPS(TargetFPS);
		}

		public static void toggleFullscreen() {
			//go windowed
			if(Raylib.IsWindowFullscreen()) {	//when going windowed raylib has to set the window size *after* toggling fullscreen and when going fullscreen it's the other way around for some reason
				Raylib.ToggleFullscreen();
			
				windowWidth = Defaults.WindowWidth;
				windowHeight = Defaults.WindowHeight;

				Raylib.SetWindowSize(windowWidth, windowHeight);
			}

			//go fullscreen
			else {
				int display = Raylib.GetCurrentMonitor();
				windowWidth = Raylib.GetMonitorWidth(display);
				windowHeight = Raylib.GetMonitorHeight(display);

				Raylib.SetWindowSize(windowWidth, windowHeight);

				Raylib.ToggleFullscreen();
			}


			//update camera
			camera.Offset.X = windowWidth / 2;
			camera.Offset.Y = windowHeight / 2;
			camera.Zoom = windowWidth / Defaults.WindowWidth;
		}
	}
}
