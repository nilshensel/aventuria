using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.Testing
{
	internal class TestProjectile : Entity {
		
		int lifeTimer = 600;

		public TestProjectile(float x, float y, float speed, float direction) {
			SetHitbox(16,16,true);

			Speed = speed;
			Direction = direction;

			X = x-8;
			Y = y-8;
		}

		public override void OnLogic() {
			if(lifeTimer > 0) lifeTimer--;
			else Destroy();
		}
	}
}
