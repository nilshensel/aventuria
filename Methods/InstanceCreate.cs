using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Methods
{
	internal partial class Method {
		public static Entity InstanceCreate(Type entityType, float X, float Y) {
			Entity e = (Entity)Activator.CreateInstance(entityType);

			e.X = X;
			e.Y = Y;

			return e;
		}
	}
}
