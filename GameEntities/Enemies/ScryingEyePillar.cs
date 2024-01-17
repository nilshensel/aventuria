using Aventuria.Engine.Methods;
using Aventuria.GameEntities.Obsticle;
using Aventuria.TextureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEyePillar : CollisionObsticle
    {
        public ScryingEyePillar(float x, float y)
        {
            X = x; 
            Y = y;
            Hitbox.Set(16, 16);

            TextureManager.LoadMTexture("eye_pillar", @"Objects\enemies\eye\eye_pillar.png", new Vector2(8, 4));
            Texture = TextureManager.Get("eye_pillar");

			Hitbox.Set(12, 14, new Vector2(6, 3));
        }
    }
}
