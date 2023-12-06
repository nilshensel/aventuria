using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.GameEntities;

namespace Aventuria.GameLevels
{
	internal class TestLevel : Level
	{
		public override void OnStart()
		{
			new TestCollider();
			new TestCollider();
			new TestCollider();
			new TestCollider();

			new TestEntity();
		}

	}
}
