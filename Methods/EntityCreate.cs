using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Methods
{
	internal partial class Method {
		public static Entity EntityCreate(Type entityType, float X, float Y, int depth = 0) {	// to get the type of a class use typeof(className)
			Entity e = (Entity)Activator.CreateInstance(entityType);

			e.X = X;
			e.Y = Y;

			e.Depth = depth;

			return e;
		}
	}
}
