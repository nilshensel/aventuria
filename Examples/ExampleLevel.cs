using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;

namespace Aventuria.Examples
{
	internal class ExampleLevel : Level
	{
		public override void OnStart()
		{
			new DefaultLevel();
			
		}
	}
}
