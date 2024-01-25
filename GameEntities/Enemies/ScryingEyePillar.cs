using Aventuria.GameEntities.Obsticle;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class ScryingEyePillar : CollisionObsticle
    {
        public ScryingEyePillar(float x, float y)
        {
            X = x;
            Y = y;
            Hitbox.Set(12, 14, new Vector2(6, 3));
            TextureManager.LoadMTexture("eye_pillar", @"Objects\enemies\eye\eye_pillar.png", new Vector2(8, 4));
            Texture = TextureManager.Get("eye_pillar");
        }
    }
}
