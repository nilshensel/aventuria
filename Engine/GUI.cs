using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria {
	internal class GUI {
		public static Camera2D Camera = new Camera2D(
			new Vector2(0f, 0f),
			new Vector2(0, 0),
			0.0f,
			1.0f
		);
		
		public static void Update() {
			Camera.Zoom = View.Zoom * ((float)Raylib.GetScreenWidth() / Defaults.WindowWidth);
		}
	}
}
