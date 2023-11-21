using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria
{
	internal class Level {
		public static void Load(Level level) {
			Program.currentLevel.OnEnd();
			
			if(Program.entityList.Count > 0) {
				for(int i=Program.entityList.Count-1; i>=0; i--) {
					if(!Program.entityList[i].IsPersistent) Program.entityList[i].Destroy();
				}
			}

			Program.currentLevel = level;

			Program.currentLevel.OnStart();
		}

		public virtual void OnStart() {}
		public virtual void OnEnd() {}

	}
}
