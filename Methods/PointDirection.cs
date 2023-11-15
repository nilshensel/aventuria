using System;
using System.Numerics;

namespace Aventuria.Methods
{
	internal static partial class Method {
		public static double PointDirection(double originX, double originY, double targetX, double targetY) {
			double radians = Math.Atan2(originY - targetY, targetX - originX);
			double degrees = radians * (180 / Math.PI);

			return degrees;
		}

		public static double PointDirection(Vector2 origin, Vector2 target) {
			return PointDirection(origin.X, origin.Y, target.X, target.Y);
		}
	}
}
