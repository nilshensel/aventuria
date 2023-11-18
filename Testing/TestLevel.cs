using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;

namespace Aventuria.Testing {
	internal class TestLevel : Level {
		
		public static MouseDepthEntity mouseEnt;

		public override void OnStart() {
			for(int i = 0; i < 5; i++) {
				new GenericDepthEntity();
			}

			mouseEnt = new MouseDepthEntity();
		}
	}
}
