using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Aventuria.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.TextureManagement;

namespace Aventuria.GameEntities {
	internal class FXParticle : Entity {
		
		public int LifeTimer = -1;
		public bool BounceOffSolid = false;

		Entity? startingEntity;

		public FXParticle(float x, float y, ManagedTexture texture, float animationSpeed = 0.1f, double direction = 0, double speed = 0) {
			Texture = texture;
			TextureSpeed = animationSpeed;

			X = x;
			Y = y;

			Direction = direction;
			Speed = speed;

			startingEntity = Method.EntityCollisionPlace(this, Position, typeof(CollisionObsticle));
		}
		
		public override void BeginLogic() {
			
			if(BounceOffSolid) {
				if(startingEntity == null || !Method.EntityCollisionPlace(this, Position, startingEntity)) {
					if(Method.EntityCollisionPlace(this, (float)(X + HorizontalSpeed), Y, typeof(CollisionObsticle)) != null) HorizontalSpeed *= -1;
					if(Method.EntityCollisionPlace(this, X, (float)(Y + VerticalSpeed), typeof(CollisionObsticle)) != null) VerticalSpeed *= -1;
				}
			}

			if(LifeTimer > 0) LifeTimer--;
			else if(LifeTimer == 0) {
				Destroy();
				LifeTimer--;
			}

			if(TextureFrame + TextureSpeed >= Texture.FrameCount) Destroy();
		}

	}
}
