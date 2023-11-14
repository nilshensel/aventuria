using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Methods
{
	internal static partial class Method {
		public static double LengthDirectionX(double length, double direction) {
			return length * Math.Cos(direction * Math.PI / -180);
		}
		
		public static double LengthDirectionY(double length, double direction) {
			return length * Math.Sin(direction * Math.PI / -180);
		}
	}
}
