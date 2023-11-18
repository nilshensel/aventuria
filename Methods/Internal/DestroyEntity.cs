using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Methods.Internal
{
	internal static partial class IMethod {

		internal static void InternalDestroyEntity(Entity e) {
			if(e.OnDestroyFlag) e.OnDestroy();

			if(Program.entityList.Contains(e)) Program.entityList.Remove(e);

			if(Program.layerList[e.Depth].Contains(e)) {
				Program.layerList[e.Depth].Remove(e);
				if(Program.layerList[e.Depth].Count <= 0) Program.layerList.Remove(e.Depth);
			}
		}
	}
}
