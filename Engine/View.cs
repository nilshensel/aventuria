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
				Zoom = targetZoom;
			}
		#endregion

		#region position and movement
			private static float delay = 1;
			public static float Delay {
				get => delay;
				set => delay = Math.Max(1, value);
			}

			public static float targetX;	//maybe target X and Y should be a point with fields to access the values?

			public static float targetY;	//target x and y should only be changed using SetTargetPosition (outside of the view class), setting these to private

			public static Entity? followEntity;	//reference to the entity that the view should be following


			public static void SetTargetPosition(float x, float y, bool jump)
			{
				targetX = x;

				targetY = y;

				if (jump)
				{
				View.camera.Target = new Vector2(targetX, targetY);
				}
			}
		#endregion

		#region zoom
			private static float windowScaleZoom { get => windowWidth / Defaults.WindowWidth; }
			private static float targetZoom = 1;
			
			public static float Zoom {
				get => targetZoom;
				set {
					targetZoom = value;
					camera.Zoom = targetZoom * windowScaleZoom;
				}
			}
		#endregion

		#region screenshake
			private static float screenShakeStrength;
			private static float screenShakeRemain;
			private static float screenShakeDuration;


			public static void SetScreenshake(float amount, float duration) {
				if(amount > screenShakeRemain) {
					screenShakeStrength = amount;
					screenShakeRemain = screenShakeStrength;

					screenShakeDuration = duration;
				}
			}
		#endregion
		

		private static Camera2D camera = new Camera2D(
			new Vector2((float)(windowWidth * 0.5), (float)(windowHeight * 0.5)),
			new Vector2(0, 0),
			0.0f,
			1.0f
		);

		public static Camera2D Camera { get => camera; }



		public static void Update() {
			//following
			if (followEntity != null) {
			targetX = followEntity.X;
			targetY = followEntity.Y;
			}

			//position
			camera.Target.X += (targetX - camera.Target.X) / delay;
			camera.Target.Y += (targetY - camera.Target.Y) / delay;

			//scrreenshake
			if(screenShakeRemain > 0) {
				Random r = new Random();
				camera.Target.X += r.Next(-(int)screenShakeRemain, (int)screenShakeRemain);
				camera.Target.Y += r.Next(-(int)screenShakeRemain, (int)screenShakeRemain);

				screenShakeRemain = Math.Max(0, screenShakeRemain-(1/screenShakeDuration)*screenShakeStrength);
			}
		}
	}
}
