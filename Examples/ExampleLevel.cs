using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;

namespace Aventuria.Examples
{
	internal class ExampleLevel : Level {

		public override void OnStart() {
			Method.InstanceCreate(typeof(ExampleEntity), -(int)(View.windowWidth * 0.5) + 16, -(int)(View.windowHeight * 0.5) + 16);
			//you can alternatively create an entity by using it's constructor
		}

	}
}
