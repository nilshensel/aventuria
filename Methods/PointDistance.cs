using System;
using System.Numerics;


namespace Aventuria.Methods
{
	internal static partial class Method {
		public static double PointDistance(double X1, double Y1, double X2, double Y2) {
			// a² + b² = c²
			double Xdist = Math.Pow(X2 - X1, 2);
			double Ydist = Math.Pow(Y1 - Y2, 2);
			double dist = Math.Sqrt(Xdist + Ydist);

			return dist;
		}

		public static double PointDistance(Vector2 p1, Vector2 p2) {
			return PointDistance(p1.X, p1.Y, p2.X, p2.Y);
		}
	}
}
