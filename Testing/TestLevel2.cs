using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;

namespace Aventuria.Testing {
	internal class TestLevel2 : Level {
		public override void OnStart() {
			new TestPlayer();
		}
	}
}
