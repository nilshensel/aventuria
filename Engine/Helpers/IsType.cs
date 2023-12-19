using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Engine.Helpers {
	public partial class Helpers {
		public static bool IsType<T>(ref T obj, Type targetType) {
			if(obj == null) return false;

			Type objType = obj.GetType();
			return objType == targetType || objType.IsSubclassOf(targetType);
		}
	}
}
