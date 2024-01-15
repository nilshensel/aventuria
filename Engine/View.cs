using System.Numerics;
using Raylib_cs;

namespace Aventuria
{
    public static class View
	{
	
		#region window
			
			//raylib has no functions to get window width or height so we're tracking them here
			private static int baseWindowWidth = Defaults.WindowWidth;
			private static int baseWindowHeight = Defaults.WindowHeight;

			private static int lastWindowedWidth = Defaults.WindowWidth;
			private static int lastWindowedHeight = Defaults.WindowHeight;

			public static void WindowInit() {
				Raylib.SetConfigFlags(ConfigFlags.FLAG_WINDOW_RESIZABLE);
				Raylib.InitWindow(Defaults.WindowWidth, Defaults.WindowHeight, Defaults.WindowTitle);

				Raylib.SetWindowMinSize(Defaults.WindowWidth, Defaults.WindowHeight);	//raylib crashes when the window size is lower than this

				Raylib.SetTargetFPS(Defaults.TargetFPS);
			}

			
			/// <summary>
			/// toggles between fullscreen and windowed mode
			/// </summary>
			public static void ToggleFullscreen() {
				//go windowed
				if(Raylib.IsWindowFullscreen()) {	//when going windowed raylib has to set the window size *after* toggling fullscreen and when going fullscreen it's the other way around for some reason
					Raylib.ToggleFullscreen();
				
					Raylib.SetWindowSize(
						lastWindowedWidth, 
						lastWindowedHeight
					);
				}

				//go fullscreen
				else {
					lastWindowedWidth = Raylib.GetScreenWidth();
					lastWindowedHeight = Raylib.GetScreenHeight();

					int display = Raylib.GetCurrentMonitor();
					Raylib.SetWindowSize(
						Raylib.GetMonitorWidth(display), 
						Raylib.GetMonitorHeight(display)
					);

					Raylib.ToggleFullscreen();
				}
			}


			/// <summary>
			/// <para> sets the window width and height. </para>
			/// <para> THIS WILL UPDATE THE DEFAULT WINDOW WIDTH AND HEIGHT! </para>
			/// </summary>
			/// <param name="width"></param>
			/// <param name="height"></param>
			public static void SetWindowSize(int width, int height, bool setBase = true) {
				if(Raylib.IsWindowFullscreen()) { 
					Console.WriteLine("You cannot change the window dimesions while in fullscreen mode!"); 
					return;
				}

				if(setBase) {
					baseWindowWidth = width;
					baseWindowHeight = height;
				}
				
				Raylib.SetWindowSize(width, height);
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


			public static void SetTargetPosition(float x, float y, bool jump) {
				targetX = x;

				targetY = y;

				if (jump) {
					View.Camera.Target = new Vector2(targetX, targetY);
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


		#region GUI
			public static Camera2D GuiCamera = new Camera2D(
				new Vector2(0f, 0f),
				new Vector2(0, 0),
				0.0f,
				1.0f
			);
		#endregion

		#region camera
			public static Camera2D Camera = new Camera2D(
				new Vector2((float)(Raylib.GetScreenWidth() * 0.5), (float)(Raylib.GetScreenHeight() * 0.5)),
				new Vector2(0, 0),
				0.0f,
				1.0f
			);
		#endregion

		public static float Zoom = 1;


		public static void Update() {
			//following
			if (followEntity != null) {
			targetX = followEntity.X;
			targetY = followEntity.Y;
			}

			//position
			Camera.Target.X += (targetX - Camera.Target.X) / delay;
			Camera.Target.Y += (targetY - Camera.Target.Y) / delay;

			//zoom and offset depending on window size
			Camera.Zoom = Zoom * ((float)Raylib.GetScreenWidth() / baseWindowWidth);

			Camera.Offset.X = Raylib.GetScreenWidth() / 2;
			Camera.Offset.Y = Raylib.GetScreenHeight() / 2;

			//scrreenshake
			if(screenShakeRemain > 0) {
				Camera.Target.X += Program.GameRandom.Next(-(int)screenShakeRemain, (int)screenShakeRemain);
				Camera.Target.Y += Program.GameRandom.Next(-(int)screenShakeRemain, (int)screenShakeRemain);

				screenShakeRemain = Math.Max(0, screenShakeRemain-(1/screenShakeDuration)*screenShakeStrength);
			}

			//update GUI camera
			GuiCamera.Zoom = Camera.Zoom;
		}
	}
}
