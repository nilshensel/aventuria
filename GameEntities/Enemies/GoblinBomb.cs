using Aventuria.Engine.Methods;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using System.Numerics;

namespace Aventuria.GameEntities.Enemies
{
    internal class GoblinBomb : Enemy
    {
        public GoblinBomb(float x, float y) : base()
        {
            X = x;
            Y = y;

            MaxHP = 150;
            CurrentHP = MaxHP;
			 
			Hitbox.Set(18, 14, new Vector2(9, 14));

            TextureManager.LoadMTexture("gobbomb_idle", @"Objects\enemies\goblinbomb\gobbomb_idle.png", new Vector2(13, 20), 2);
            TextureManager.LoadMTexture("gobbomb_run", @"Objects\enemies\goblinbomb\gobbomb_run.png", new Vector2(13, 20), 6);
			hurtTexture = TextureManager.LoadMTexture("gobbomb_hurt", @"Objects\enemies\goblinbomb\gobbomb_hurt.png", new Vector2(13, 20), 2);
        }

        public override void OnLogic()
        {
            if (Method.EntityCollisionPlace(this, Position, EntitySpawner.player))
            {
                attack(40);
                takeDamage(MaxHP);
            }
            else
            {
                move(4, Method.PointDirection(Position, EntitySpawner.player.Position));
                if (Speed == 0)
                {
                    Texture = TextureManager.Get("gobbomb_idle");
                }
                else
                {
                    Texture = TextureManager.Get("gobbomb_run");
                }
            }
        }
    }
}
