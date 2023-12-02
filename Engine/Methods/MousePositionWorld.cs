using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;

namespace Aventuria.Methods
{
	internal static partial class Method {
		public static double GetMouseWorldX() {
			Vector2 pos = Raylib.GetScreenToWorld2D( new Vector2(Raylib.GetMouseX(), Raylib.GetMouseY()), View.Camera);
			return pos.X;
		}

		public static double GetMouseWorldY() {
			Vector2 pos = Raylib.GetScreenToWorld2D( new Vector2(Raylib.GetMouseX(), Raylib.GetMouseY()), View.Camera);
			return pos.Y;
		}
	}
}
