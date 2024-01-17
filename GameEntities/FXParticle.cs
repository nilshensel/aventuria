using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.TextureManagement;

namespace Aventuria.GameEntities {
	internal class FXParticle : Entity {
		
		public FXParticle(float x, float y, ManagedTexture texture, float animationSpeed = 0.1f, double direction = 0, double speed = 0) {
			Texture = texture;
			TextureSpeed = animationSpeed;

			X = x;
			Y = y;

			Direction = direction;
			Speed = speed;
		}
		
		public override void BeginLogic() {
			if(TextureFrame + TextureSpeed >= Texture.FrameCount) Destroy();
		}

	}
}
