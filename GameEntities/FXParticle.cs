using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Aventuria.TextureManagement;

namespace Aventuria.GameEntities.Enemies
{
    internal class FXParticle : Entity
    {
        public FXParticle(float x, float y, ManagedTexture texture)
        {
            X = x;
            Y = y;

			Texture = texture;
        }

        public override void OnLogic()
        {
            if (Texture == null) {
				Destroy();
				return;
			}

			if (Math.Floor(TextureFrame) == Texture.FrameCount - 1) Destroy();
        }
    }
}
